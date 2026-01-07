using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
	// Token: 0x02000021 RID: 33
	public partial class frm_UpdateVersion : Form
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x0002C57C File Offset: 0x0002A97C
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_UpdateVersion.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_UpdateVersion.__ENCList.Count == frm_UpdateVersion.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_UpdateVersion.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_UpdateVersion.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_UpdateVersion.__ENCList[num] = frm_UpdateVersion.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_UpdateVersion.__ENCList.RemoveRange(num, frm_UpdateVersion.__ENCList.Count - num);
						frm_UpdateVersion.__ENCList.Capacity = frm_UpdateVersion.__ENCList.Count;
					}
					frm_UpdateVersion.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0002C68C File Offset: 0x0002AA8C
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0002C6A4 File Offset: 0x0002AAA4
		internal virtual TextBox txtFolder
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFolder;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFolder = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0002C6B0 File Offset: 0x0002AAB0
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x0002C6C8 File Offset: 0x0002AAC8
		internal virtual Label Label8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label8 = value;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0002C6D4 File Offset: 0x0002AAD4
		public frm_UpdateVersion()
		{
			base.Load += this.frm_UpdateVersion_Load;
			frm_UpdateVersion.__ENCAddToList(this);
			this.mv_bFileHasChanged = false;
			this.InitializeComponent();
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0002C744 File Offset: 0x0002AB44
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0002C75C File Offset: 0x0002AB5C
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0002C768 File Offset: 0x0002AB68
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0002C780 File Offset: 0x0002AB80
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

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0002C78C File Offset: 0x0002AB8C
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0002C7A4 File Offset: 0x0002ABA4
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0002C7B0 File Offset: 0x0002ABB0
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0002C7C8 File Offset: 0x0002ABC8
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0002C7D4 File Offset: 0x0002ABD4
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0002C7EC File Offset: 0x0002ABEC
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0002C7F8 File Offset: 0x0002ABF8
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0002C810 File Offset: 0x0002AC10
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

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0002C81C File Offset: 0x0002AC1C
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0002C834 File Offset: 0x0002AC34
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

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0002C840 File Offset: 0x0002AC40
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0002C858 File Offset: 0x0002AC58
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0002C8B8 File Offset: 0x0002ACB8
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0002C8D0 File Offset: 0x0002ACD0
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

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0002C8DC File Offset: 0x0002ACDC
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0002C8F4 File Offset: 0x0002ACF4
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

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0002C900 File Offset: 0x0002AD00
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0002C918 File Offset: 0x0002AD18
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0002C924 File Offset: 0x0002AD24
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0002C93C File Offset: 0x0002AD3C
		internal virtual Button cmdVerPath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdVerPath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdVerPath_Click);
				bool flag = this._cmdVerPath != null;
				if (flag)
				{
					this._cmdVerPath.Click -= value2;
				}
				this._cmdVerPath = value;
				flag = (this._cmdVerPath != null);
				if (flag)
				{
					this._cmdVerPath.Click += value2;
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0002C99C File Offset: 0x0002AD9C
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0002C9B4 File Offset: 0x0002ADB4
		internal virtual ComboBox CboVerType
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboVerType;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._CboVerType = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0002C9C0 File Offset: 0x0002ADC0
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0002C9D8 File Offset: 0x0002ADD8
		internal virtual TextBox txtVersion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0002C9E4 File Offset: 0x0002ADE4
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0002C9FC File Offset: 0x0002ADFC
		internal virtual TextBox txtCapacity
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0002CA08 File Offset: 0x0002AE08
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0002CA20 File Offset: 0x0002AE20
		internal virtual CheckBox chkCompressFile
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0002CA2C File Offset: 0x0002AE2C
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0002CA44 File Offset: 0x0002AE44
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

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0002CA50 File Offset: 0x0002AE50
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0002CA68 File Offset: 0x0002AE68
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

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0002CA74 File Offset: 0x0002AE74
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0002CA8C File Offset: 0x0002AE8C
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0002CA98 File Offset: 0x0002AE98
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0002CAB0 File Offset: 0x0002AEB0
		internal virtual DateTimePicker dtmDateUpdate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._dtmDateUpdate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._dtmDateUpdate = value;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0002DA5C File Offset: 0x0002BE5C
		private void frm_UpdateVersion_Load(object sender, EventArgs e)
		{
			this.txtCapacity.BackColor = Color.WhiteSmoke;
			this.txtFilePath.BackColor = Color.WhiteSmoke;
			this.txtVersion.BackColor = Color.WhiteSmoke;
			this.cmdSave.Enabled = false;
			switch (this.mv_intStatus)
			{
			case 0:
				this.LoadDataForUpdate();
				break;
			case 1:
				this.CboVerType.SelectedIndex = 0;
				break;
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0002DADC File Offset: 0x0002BEDC
		private void LoadDataForUpdate()
		{
			try
			{
				this.txtFilePath.Text = this.mv_sFileName;
				this.txtCapacity.Text = Conversions.ToString(this.mv_dblCapacity);
				this.txtVersion.Text = this.mv_sFileVersion;
				this.txtDesc.Text = this.mv_sDesc;
				this.txtFolder.Text = this.mv_sFolderName;
				this.chkCompressFile.Checked = Conversions.ToBoolean(Interaction.IIf(this.mv_intRar == 1, true, false));
				this.CboVerType.SelectedIndex = Conversions.ToInteger(Interaction.IIf(this.mv_intPatch == 1, 0, 1));
				this.cmdSave.Enabled = true;
				this.chkCompressFile.Enabled = false;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0002DBE0 File Offset: 0x0002BFE0
		private void cmdVerPath_Click(object sender, EventArgs e)
		{
			OpenFileDialog sv_oDiag = new OpenFileDialog();
			sv_oDiag.Title = "Chọn file XML chứa cấu hình";
			sv_oDiag.Multiselect = true;
			sv_oDiag.Filter = "All files|*.*|DLL file|*.dll";
			bool flag = sv_oDiag.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				this.txtFilePath.Text = sv_oDiag.FileName;
				this.lstfiles = sv_oDiag.FileNames;
				this.ToolTip1.SetToolTip(this.txtFilePath, sv_oDiag.FileName);
				FileVersionInfo _FileVersionInfo = FileVersionInfo.GetVersionInfo(this.txtFilePath.Text);
				this.txtVersion.Text = _FileVersionInfo.ProductVersion;
				FileInfo _FileProperty = new FileInfo(this.txtFilePath.Text);
				this.txtCapacity.Text = Conversions.ToString(_FileProperty.Length) + " bytes";
				flag = _FileProperty.Extension.ToUpper().Equals(".RAR");
				if (flag)
				{
					this.chkCompressFile.Enabled = false;
					this.chkCompressFile.Checked = false;
				}
				this.mv_bFileHasChanged = true;
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0002DCFC File Offset: 0x0002C0FC
		public bool bIsLastestVersion(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool bIsLastestVersion;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				bool flag = sv_ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsLastestVersion = true;
				}
				else
				{
					bIsLastestVersion = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion = false;
			}
			return bIsLastestVersion;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0002DDBC File Offset: 0x0002C1BC
		public int iGetNewestRole()
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = "SELECT max(PK_intID) from Sys_VERSION WHERE  FP_sBranchID=N'" + globalModule.gv_sBranchID + "'";
			int iGetNewestRole;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				iGetNewestRole = Conversions.ToInteger(sv_ds.Tables[0].Rows[0][0]);
			}
			catch (Exception ex)
			{
				iGetNewestRole = -1;
			}
			return iGetNewestRole;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0002DE54 File Offset: 0x0002C254
		private void cmdSave_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					bool flag = this.mv_intStatus == 1;
					bool flag2;
					if (flag)
					{
						flag2 = (Operators.CompareString(this.txtFilePath.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFilePath.Text.Trim(), "\\", CompareMethod.Binary) == 0);
						if (flag2)
						{
							return;
						}
						string sFileName = this.txtFilePath.Text.Substring(this.txtFilePath.Text.LastIndexOf("\\") + 1);
					}
					flag2 = (this.mv_intStatus == 1);
					if (flag2)
					{
						int totalfile = this.lstfiles.Length;
						object idx = 0;
						flag2 = !this.bCheckData();
						if (flag2)
						{
							return;
						}
						this.Cursor = Cursors.WaitCursor;
						foreach (string sfile in this.lstfiles)
						{
							this.txtFilePath.Text = sfile;
							FileVersionInfo _FileVersionInfo = FileVersionInfo.GetVersionInfo(sfile);
							this.txtVersion.Text = _FileVersionInfo.ProductVersion;
							FileInfo _FileProperty = new FileInfo(sfile);
							long tick = _FileProperty.LastWriteTime.Ticks;
							this.txtCapacity.Text = Conversions.ToString(_FileProperty.Length) + " bytes";
							flag2 = _FileProperty.Extension.ToUpper().Equals(".RAR");
							if (flag2)
							{
								this.chkCompressFile.Enabled = false;
								this.chkCompressFile.Checked = false;
							}
							idx = Operators.AddObject(idx, 1);
							this.lblStatus.Text = "Đang cập nhật: " + idx.ToString() + "/" + totalfile.ToString();
							this.lblStatus.Refresh();
							flag2 = !File.Exists(sfile);
							if (flag2)
							{
								return;
							}
							flag2 = this.chkCompressFile.Checked;
							if (flag2)
							{
								flag = !File.Exists(Application.StartupPath + "\\WINRAR\\WINRAR.EXE");
								if (flag)
								{
									OpenFileDialog sv_oDlg = new OpenFileDialog();
									sv_oDlg.Title = "Chọn đến thư mục chứa ứng dụng Winrar";
									sv_oDlg.Filter = "Winrar|Winrar.exe";
									flag2 = (sv_oDlg.ShowDialog() == DialogResult.OK);
									if (flag2)
									{
										flag = !Directory.Exists(Application.StartupPath + "\\WINRAR");
										if (flag)
										{
											Directory.CreateDirectory(Application.StartupPath + "\\WINRAR");
										}
										File.Copy(sv_oDlg.FileName, Application.StartupPath + "\\WINRAR\\WINRAR.EXE", true);
										MessageBox.Show("Hãy nhấn lại nút Ghi để thực hiện cập nhật phiên bản", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										return;
									}
								}
							}
							flag2 = this.chkCompressFile.Checked;
							if (flag2)
							{
								flag = this.CompressFile(sfile);
								if (flag)
								{
								}
							}
							string[] arrFilename = Strings.Split(sfile, "\\", -1, CompareMethod.Binary);
							string sRarFile = this.txtFilePath.Text.Replace(this.txtFilePath.Text.Substring(this.txtFilePath.Text.LastIndexOf(".") + 1), "RAR");
							Array.Reverse(arrFilename);
							flag2 = File.Exists(sRarFile);
							FileStream fs;
							int intRar;
							if (flag2)
							{
								fs = new FileStream(sRarFile, FileMode.Open);
								intRar = 1;
							}
							else
							{
								fs = new FileStream(this.txtFilePath.Text, FileMode.Open);
								intRar = 0;
							}
							BinaryReader rd = new BinaryReader(fs);
							byte[] arrData = rd.ReadBytes((int)fs.Length);
							fs.Flush();
							fs.Close();
							flag2 = this.SaveFile(arrFilename[0], this.txtFolder.Text.Trim(), Conversions.ToString(Interaction.IIf(arrFilename[0].LastIndexOf(".") != -1, arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrFilename[0] + ".rar")), arrData, this.txtVersion.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0)), Conversions.ToDecimal(this.txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), this.txtDesc.Text.Trim(), tick);
							if (flag2)
							{
								flag = File.Exists(sRarFile);
								if (flag)
								{
									File.Delete(sRarFile);
								}
								DataRow dr = frm_ListUpdateVersion.mv_DSVersion.Tables[0].NewRow();
								DataRow dataRow = dr;
								dataRow["PK_intID"] = this.iGetNewestRole();
								dataRow["sFileName"] = arrFilename[0].Substring(0, arrFilename[0].LastIndexOf("."));
								dataRow["sRarFileName"] = arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar");
								dataRow["sVersion"] = this.txtVersion.Text;
								dataRow["intRar"] = intRar;
								dataRow["sFolder"] = this.txtFolder.Text.Trim();
								dataRow["intPatch"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0));
								dataRow["tUpdatedDate"] = this.dtmDateUpdate.Value;
								dataRow["dblCapacity"] = Conversions.ToDouble(this.txtCapacity.Text.Trim().ToUpper().Replace("BYTES", ""));
								dataRow["sDesc"] = this.txtDesc.Text.Trim();
								frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows.Add(dr);
								frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
								this.txtFilePath.Text = "";
								this.txtCapacity.Text = "";
								this.txtDesc.Text = "";
								this.txtVersion.Text = "";
								this.cmdSave.Enabled = false;
								this.cmdVerPath.Focus();
							}
						}
						MessageBox.Show("Đã cập nhật các file cập nhật lên Server thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						flag2 = this.mv_bFileHasChanged;
						if (flag2)
						{
							flag = !this.bCheckData();
							if (flag)
							{
								return;
							}
							this.Cursor = Cursors.WaitCursor;
							flag2 = !File.Exists(this.txtFilePath.Text);
							if (flag2)
							{
								return;
							}
							FileInfo _FileProperty2 = new FileInfo(this.txtFilePath.Text);
							long tick2 = _FileProperty2.LastWriteTime.Ticks;
							flag2 = this.chkCompressFile.Checked;
							if (flag2)
							{
								flag = !File.Exists(Application.StartupPath + "\\WINRAR\\WINRAR.EXE");
								if (flag)
								{
									OpenFileDialog sv_oDlg2 = new OpenFileDialog();
									sv_oDlg2.Title = "Chọn đến thư mục chứa ứng dụng Winrar";
									sv_oDlg2.Filter = "Winrar|Winrar.exe";
									flag2 = (sv_oDlg2.ShowDialog() == DialogResult.OK);
									if (flag2)
									{
										flag = !Directory.Exists(Application.StartupPath + "\\WINRAR");
										if (flag)
										{
											Directory.CreateDirectory(Application.StartupPath + "\\WINRAR");
										}
										File.Copy(sv_oDlg2.FileName, Application.StartupPath + "\\WINRAR\\WINRAR.EXE", true);
										MessageBox.Show("Hãy nhấn lại nút Ghi để thực hiện cập nhật phiên bản", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
										return;
									}
								}
							}
							flag2 = this.chkCompressFile.Checked;
							if (flag2)
							{
								flag = this.CompressFile(this.txtFilePath.Text);
								if (flag)
								{
								}
							}
							string[] arrFilename2 = Strings.Split(this.txtFilePath.Text, "\\", -1, CompareMethod.Binary);
							string sRarFile2 = this.txtFilePath.Text.Replace(this.txtFilePath.Text.Substring(this.txtFilePath.Text.LastIndexOf(".") + 1), "RAR");
							Array.Reverse(arrFilename2);
							flag2 = File.Exists(sRarFile2);
							FileStream fs2;
							int intRar2;
							if (flag2)
							{
								fs2 = new FileStream(sRarFile2, FileMode.Open);
								intRar2 = 1;
							}
							else
							{
								fs2 = new FileStream(this.txtFilePath.Text, FileMode.Open);
								intRar2 = 0;
							}
							BinaryReader rd2 = new BinaryReader(fs2);
							byte[] arrData2 = rd2.ReadBytes((int)fs2.Length);
							fs2.Flush();
							fs2.Close();
							flag2 = this.UpdateVersion(this.mv_intID, arrFilename2[0], this.txtFolder.Text.Trim(), Conversions.ToString(Interaction.IIf(arrFilename2[0].LastIndexOf(".") != -1, arrFilename2[0].Replace(arrFilename2[0].Substring(arrFilename2[0].LastIndexOf(".") + 1), "rar"), arrFilename2[0] + ".rar")), arrData2, this.txtVersion.Text.Trim(), (short)intRar2, Conversions.ToShort(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0)), Conversions.ToDecimal(this.txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), this.txtDesc.Text.Trim(), tick2, this.mv_bFileHasChanged);
							if (flag2)
							{
								this.lblStatus.Text = "";
								this.lblStatus.Refresh();
								flag2 = File.Exists(sRarFile2);
								if (flag2)
								{
									File.Delete(sRarFile2);
								}
								try
								{
									foreach (object obj in frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows)
									{
										DataRow dr2 = (DataRow)obj;
										flag2 = Operators.ConditionalCompareObjectEqual(dr2["PK_intID"], this.mv_intID, false);
										if (flag2)
										{
											DataRow dataRow2 = dr2;
											dataRow2["sFileName"] = arrFilename2[0].Substring(0, arrFilename2[0].LastIndexOf("."));
											dataRow2["sRarFileName"] = arrFilename2[0].Replace(arrFilename2[0].Substring(arrFilename2[0].LastIndexOf(".") + 1), "rar");
											dataRow2["sVersion"] = this.txtVersion.Text;
											dataRow2["intRar"] = this.mv_intRar;
											dataRow2["sFolder"] = this.txtFolder.Text.Trim();
											dataRow2["intPatch"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0));
											dataRow2["tUpdatedDate"] = this.dtmDateUpdate.Value;
											dataRow2["dblCapacity"] = Conversions.ToDouble(this.txtCapacity.Text.Trim().ToUpper().Replace("BYTES", ""));
											dataRow2["sDesc"] = this.txtDesc.Text.Trim();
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
								frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
								MessageBox.Show("Đã cập nhật lại phiên bản của file " + this.mv_sFileName + " thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.Close();
							}
						}
						else
						{
							byte[] arrData3;
							flag2 = this.UpdateVersion(this.mv_intID, "OK", this.txtFolder.Text.Trim(), "OK", arrData3, "OK", 1, Conversions.ToShort(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0)), 1000m, this.txtDesc.Text.Trim(), unchecked(-((this.mv_bFileHasChanged > false) ? 1L : 0L)) ? 1L : 0L, false);
							if (flag2)
							{
								this.lblStatus.Text = "";
								this.lblStatus.Refresh();
								try
								{
									foreach (object obj2 in frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows)
									{
										DataRow dr3 = (DataRow)obj2;
										flag2 = Operators.ConditionalCompareObjectEqual(dr3["PK_intID"], this.mv_intID, false);
										if (flag2)
										{
											DataRow dataRow3 = dr3;
											dataRow3["intPatch"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.CboVerType.SelectedIndex == 0, 1, 0));
											dataRow3["tUpdatedDate"] = this.dtmDateUpdate.Value;
											dataRow3["sDesc"] = this.txtDesc.Text.Trim();
											break;
										}
									}
								}
								finally
								{
									IEnumerator enumerator2;
									flag2 = (enumerator2 is IDisposable);
									if (flag2)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
								frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
								MessageBox.Show("Đã cập nhật lại phiên bản của file " + this.mv_sFileName + " thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.Close();
							}
						}
					}
					this.Cursor = Cursors.Default;
				}
				catch (Exception ex)
				{
					this.Cursor = Cursors.Default;
				}
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0002ECF8 File Offset: 0x0002D0F8
		private bool bCheckData()
		{
			bool bCheckData;
			try
			{
				bool flag = this.txtFilePath.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn chưa chọn File để cập nhật!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.cmdVerPath.Focus();
					bCheckData = false;
				}
				else
				{
					bCheckData = true;
				}
			}
			catch (Exception ex)
			{
			}
			return bCheckData;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0002ED70 File Offset: 0x0002D170
		private bool CompressFile(string pv_sFilePath)
		{
			bool CompressFile;
			try
			{
				string pStartupPath = Application.StartupPath;
				ProcessStartInfo info = new ProcessStartInfo();
				string pv_sRarFile = pv_sFilePath.Replace(pv_sFilePath.Substring(checked(pv_sFilePath.LastIndexOf(".") + 1)), "RAR");
				info.FileName = pStartupPath + "\\WinRAR\\WinRAR.exe";
				info.Arguments = string.Concat(new string[]
				{
					"a -pSYSMAN -ep -o+ \"",
					pv_sRarFile,
					"\" \"",
					pv_sFilePath,
					"\""
				});
				info.WindowStyle = ProcessWindowStyle.Hidden;
				this.lblStatus.Text = "Đang thực hiện Nén File...";
				this.lblStatus.Refresh();
				this.Refresh();
				Process pro = Process.Start(info);
				pro.WaitForExit();
				CompressFile = true;
			}
			catch (Exception ex)
			{
				CompressFile = false;
			}
			return CompressFile;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0002EE6C File Offset: 0x0002D26C
		private bool SaveFile(string pv_sFileName, string pv_sFolderName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc, long tick)
		{
			bool SaveFile;
			try
			{
				this.lblStatus.Text = "Đang thực hiện lưu File vào CSDL...";
				this.lblStatus.Refresh();
				this.Refresh();
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sFolder,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc,tUpdatedDate,tick) VALUES(@_sFileName,@_sFolder,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc,@tUpdatedDate,@tick)";
				SqlCommand cmd = new SqlCommand(strSQL, globalVariables.SqlConn);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFolder", SqlDbType.NVarChar)).Value = pv_sFolderName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@tick", SqlDbType.BigInt)).Value = tick;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.Parameters.Add(new SqlParameter("@tUpdatedDate", SqlDbType.DateTime)).Value = "#" + this.dtmDateUpdate.Text + "#";
				sqlCommand.ExecuteNonQuery();
				SaveFile = true;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
				SaveFile = false;
			}
			return SaveFile;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002F090 File Offset: 0x0002D490
		private bool UpdateVersion(int pv_intID, string pv_sFileName, string pv_sFolderName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc, long tick, bool pv_bFilehasChanged = false)
		{
			bool UpdateVersion;
			try
			{
				this.lblStatus.Text = "Đang thực hiện lưu File vào CSDL...";
				this.lblStatus.Refresh();
				this.Refresh();
				if (pv_bFilehasChanged)
				{
					string strSQL = "UPDATE Sys_VERSION SET sFileName=@_sFileName,sFolder=@_sFolder,sRarFileName=@_sRarFileName,objData=@_objData,sVersion=@_sVersion,intRar=@_intRar,intPatch=@_intpatch,dblCapacity=@_dblCapacity,sDesc=@_sDesc,tUpdatedDate=@_tUpdatedDate,tick=@tick WHERE PK_intID=" + Conversions.ToString(pv_intID);
					SqlCommand cmd = new SqlCommand(strSQL, globalVariables.SqlConn);
					SqlCommand sqlCommand = cmd;
					sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
					sqlCommand.Parameters.Add(new SqlParameter("@_sFolder", SqlDbType.NVarChar)).Value = pv_sFolderName;
					sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
					sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
					sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
					sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
					sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
					sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
					sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
					sqlCommand.Parameters.Add(new SqlParameter("@tick", SqlDbType.BigInt)).Value = tick;
					sqlCommand.Parameters.Add(new SqlParameter("@_tUpdatedDate", SqlDbType.SmallDateTime)).Value = "#" + this.dtmDateUpdate.Text + "#";
					sqlCommand.ExecuteNonQuery();
				}
				else
				{
					string strSQL2 = "UPDATE Sys_VERSION SET intPatch=@_intpatch,sFolder=@_sFolder,sDesc=@_sDesc,tUpdatedDate=@tUpdatedDate,tick=@tick WHERE PK_intID=" + Conversions.ToString(pv_intID);
					SqlCommand cmd2 = new SqlCommand(strSQL2, globalVariables.SqlConn);
					SqlCommand sqlCommand2 = cmd2;
					sqlCommand2.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
					sqlCommand2.Parameters.Add(new SqlParameter("@_sFolder", SqlDbType.NVarChar)).Value = pv_sFolderName;
					sqlCommand2.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
					sqlCommand2.Parameters.Add(new SqlParameter("@tick", SqlDbType.BigInt)).Value = tick;
					sqlCommand2.Parameters.Add(new SqlParameter("@tUpdatedDate", SqlDbType.DateTime)).Value = "#" + this.dtmDateUpdate.Text + "#";
					sqlCommand2.ExecuteNonQuery();
				}
				UpdateVersion = true;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
				UpdateVersion = false;
			}
			return UpdateVersion;
		}

		// Token: 0x040001EE RID: 494
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040001EF RID: 495
		public int mv_intStatus;

		// Token: 0x040001F0 RID: 496
		public string mv_sFileName;

		// Token: 0x040001F1 RID: 497
		public string mv_sFolderName;

		// Token: 0x040001F2 RID: 498
		public string mv_sRarFileName;

		// Token: 0x040001F3 RID: 499
		public double mv_dblCapacity;

		// Token: 0x040001F4 RID: 500
		public string mv_sFileVersion;

		// Token: 0x040001F5 RID: 501
		public int mv_intRar;

		// Token: 0x040001F6 RID: 502
		public int mv_intPatch;

		// Token: 0x040001F7 RID: 503
		public string mv_sDesc;

		// Token: 0x040001F8 RID: 504
		public int mv_intID;

		// Token: 0x040001F9 RID: 505
		public DataSet mv_ds;

		// Token: 0x040001FA RID: 506
		[AccessedThroughProperty("txtFolder")]
		private TextBox _txtFolder;

		// Token: 0x040001FB RID: 507
		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		// Token: 0x040001FC RID: 508
		public bool mv_bFileHasChanged;

		// Token: 0x040001FE RID: 510
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x040001FF RID: 511
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x04000200 RID: 512
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x04000201 RID: 513
		[AccessedThroughProperty("txtFilePath")]
		private TextBox _txtFilePath;

		// Token: 0x04000202 RID: 514
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000203 RID: 515
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000204 RID: 516
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000205 RID: 517
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x04000206 RID: 518
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000207 RID: 519
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000208 RID: 520
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000209 RID: 521
		[AccessedThroughProperty("cmdVerPath")]
		private Button _cmdVerPath;

		// Token: 0x0400020A RID: 522
		[AccessedThroughProperty("CboVerType")]
		private ComboBox _CboVerType;

		// Token: 0x0400020B RID: 523
		[AccessedThroughProperty("txtVersion")]
		private TextBox _txtVersion;

		// Token: 0x0400020C RID: 524
		[AccessedThroughProperty("txtCapacity")]
		private TextBox _txtCapacity;

		// Token: 0x0400020D RID: 525
		[AccessedThroughProperty("chkCompressFile")]
		private CheckBox _chkCompressFile;

		// Token: 0x0400020E RID: 526
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x0400020F RID: 527
		[AccessedThroughProperty("lblStatus")]
		private Label _lblStatus;

		// Token: 0x04000210 RID: 528
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000211 RID: 529
		[AccessedThroughProperty("dtmDateUpdate")]
		private DateTimePicker _dtmDateUpdate;

		// Token: 0x04000212 RID: 530
		private string[] lstfiles;
	}
}
