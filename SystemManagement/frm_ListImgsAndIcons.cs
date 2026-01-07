using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001B RID: 27
	public partial class frm_ListImgsAndIcons : Form
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0001DA70 File Offset: 0x0001BE70
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_ListImgsAndIcons.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_ListImgsAndIcons.__ENCList.Count == frm_ListImgsAndIcons.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_ListImgsAndIcons.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_ListImgsAndIcons.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_ListImgsAndIcons.__ENCList[num] = frm_ListImgsAndIcons.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_ListImgsAndIcons.__ENCList.RemoveRange(num, frm_ListImgsAndIcons.__ENCList.Count - num);
						frm_ListImgsAndIcons.__ENCList.Capacity = frm_ListImgsAndIcons.__ENCList.Count;
					}
					frm_ListImgsAndIcons.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060002AB RID: 683 RVA: 0x0001DB80 File Offset: 0x0001BF80
		public frm_ListImgsAndIcons()
		{
			base.Load += this.frm_ListImgsAndIcons_Load;
			base.KeyDown += this.frm_ListImgsAndIcons_KeyDown;
			frm_ListImgsAndIcons.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0001DC08 File Offset: 0x0001C008
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0001DC20 File Offset: 0x0001C020
		internal virtual StatusBar StatusBar1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBar1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBar1 = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0001DC2C File Offset: 0x0001C02C
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0001DC44 File Offset: 0x0001C044
		internal virtual ToolBar ToolBar1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBar1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolBarButtonClickEventHandler value2 = new ToolBarButtonClickEventHandler(this.ToolBar1_ButtonClick);
				bool flag = this._ToolBar1 != null;
				if (flag)
				{
					this._ToolBar1.ButtonClick -= value2;
				}
				this._ToolBar1 = value;
				flag = (this._ToolBar1 != null);
				if (flag)
				{
					this._ToolBar1.ButtonClick += value2;
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0001DCA4 File Offset: 0x0001C0A4
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0001DCBC File Offset: 0x0001C0BC
		internal virtual DataGrid grdList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.grdList_CurrentCellChanged);
				bool flag = this._grdList != null;
				if (flag)
				{
					this._grdList.CurrentCellChanged -= value2;
				}
				this._grdList = value;
				flag = (this._grdList != null);
				if (flag)
				{
					this._grdList.CurrentCellChanged += value2;
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0001DD1C File Offset: 0x0001C11C
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0001DD34 File Offset: 0x0001C134
		internal virtual ToolBarButton ToolBarButton1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton1 = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0001DD40 File Offset: 0x0001C140
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0001DD58 File Offset: 0x0001C158
		internal virtual ImageList ImageList1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ImageList1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ImageList1 = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0001DD64 File Offset: 0x0001C164
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0001DD7C File Offset: 0x0001C17C
		internal virtual ToolBarButton ToolBarButton6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton6 = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0001DD88 File Offset: 0x0001C188
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0001DDA0 File Offset: 0x0001C1A0
		internal virtual StatusBarPanel StatusBarPanel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel1 = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0001DDAC File Offset: 0x0001C1AC
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0001DDC4 File Offset: 0x0001C1C4
		internal virtual StatusBarPanel StatusBarPanel5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel5 = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0001DDD0 File Offset: 0x0001C1D0
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0001DDE8 File Offset: 0x0001C1E8
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn10
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn10;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn10 = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0001DDF4 File Offset: 0x0001C1F4
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x0001DE0C File Offset: 0x0001C20C
		internal virtual DataGridTableStyle Sys_IMGANDICON
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Sys_IMGANDICON;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Sys_IMGANDICON = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0001DE18 File Offset: 0x0001C218
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0001DE30 File Offset: 0x0001C230
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn1 = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0001DE3C File Offset: 0x0001C23C
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0001DE54 File Offset: 0x0001C254
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn2 = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0001DE60 File Offset: 0x0001C260
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0001DE78 File Offset: 0x0001C278
		internal virtual ToolBarButton ToolBarButton2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton2 = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0001DE84 File Offset: 0x0001C284
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0001DE9C File Offset: 0x0001C29C
		internal virtual StatusBarPanel StatusBarPanel2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel2 = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0001DEA8 File Offset: 0x0001C2A8
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0001DEC0 File Offset: 0x0001C2C0
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn3 = value;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0001E648 File Offset: 0x0001CA48
		private void frm_ListImgsAndIcons_Load(object sender, EventArgs e)
		{
			frm_ListImgsAndIcons.mv_DSImgAndIcon = this.LoadData();
			DataGrid grdList = this.grdList;
			grdList.TableStyles[0].MappingName = "Sys_IMGANDICON";
			grdList.DataSource = frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].DefaultView;
			frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].DefaultView.AllowNew = false;
			frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].DefaultView.AllowDelete = false;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001E6D8 File Offset: 0x0001CAD8
		private DataSet LoadData()
		{
			DataSet fv_DS = new DataSet();
			SqlDataAdapter fv_DA = new SqlDataAdapter("SELECT * from Sys_IMGANDICON ", globalVariables.SqlConn);
			DataSet LoadData;
			try
			{
				fv_DA.Fill(fv_DS, "Sys_IMGANDICON");
				bool flag = fv_DS == null;
				if (flag)
				{
					LoadData = new DataSet();
				}
				else
				{
					LoadData = fv_DS;
				}
			}
			catch (Exception ex)
			{
				LoadData = new DataSet();
			}
			return LoadData;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0001E754 File Offset: 0x0001CB54
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdList.Select(this.grdList.CurrentRowIndex);
				DataGrid grdList = this.grdList;
				DataGridCell currentCell = new DataGridCell(this.grdList.CurrentRowIndex, 0);
				grdList.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0001E7C0 File Offset: 0x0001CBC0
		private void ToolBar1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
		{
			object tag = e.Button.Tag;
			bool flag = Operators.ConditionalCompareObjectEqual(tag, 0, false);
			if (flag)
			{
				this.InsertVerion();
			}
			else
			{
				flag = Operators.ConditionalCompareObjectEqual(tag, 1, false);
				if (flag)
				{
					this.DeleteVersion();
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(tag, 2, false);
					if (flag)
					{
						this.Close();
					}
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0001E830 File Offset: 0x0001CC30
		private void DeleteVersion()
		{
			try
			{
				bool flag = this.grdList.VisibleRowCount > 0;
				if (flag)
				{
					int VerID = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 1]);
					string sFileName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 2]);
					flag = (MessageBox.Show("Bạn có thực sự muốn xóa file này không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
					if (flag)
					{
						bool flag2 = this.bDeleteImgAndIcon(VerID);
						if (flag2)
						{
							MessageBox.Show("Đã xóa file " + sFileName + " thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							try
							{
								foreach (object obj in frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].Rows)
								{
									DataRow dr = (DataRow)obj;
									flag2 = Operators.ConditionalCompareObjectEqual(dr["ID"], VerID, false);
									if (flag2)
									{
										frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].Rows.Remove(dr);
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
							frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].AcceptChanges();
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0001E9DC File Offset: 0x0001CDDC
		private void InsertVerion()
		{
			string s = "";
			frm_addImgAndIcon sv_oForm = new frm_addImgAndIcon();
			sv_oForm.ShowDialog();
			bool flag = !sv_oForm.mv_bCancel;
			checked
			{
				if (flag)
				{
					int num = 0;
					int num2 = sv_oForm.lstImgAndIcon.Items.Count - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						try
						{
							FileStream fs = new FileStream(Conversions.ToString(sv_oForm.lstImgAndIcon.Items[i]), FileMode.Open, FileAccess.Read);
							BinaryReader rd = new BinaryReader(fs);
							byte[] arrData = rd.ReadBytes((int)fs.Length);
							fs.Flush();
							fs.Close();
							int ID = this.InsertData(Conversions.ToString(sv_oForm.lstImgAndIcon.Items[i]), arrData);
							flag = (ID != -1);
							if (flag)
							{
								DataRow Dr = frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].NewRow();
								DataRow dataRow = Dr;
								dataRow["ID"] = ID;
								dataRow["sFilePath"] = RuntimeHelpers.GetObjectValue(sv_oForm.lstImgAndIcon.Items[i]);
								dataRow["sFileName"] = Path.GetFileName(sv_oForm.lstImgAndIcon.Items[i].ToString());
								frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].Rows.Add(Dr);
							}
						}
						catch (Exception ex)
						{
							s = s + ex.Message + "\r\n";
						}
						i++;
					}
					flag = (Operators.CompareString(s, "", false) != 0);
					if (flag)
					{
						MessageBox.Show("Một số file bị cấm truy cập \r\n" + s, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].AcceptChanges();
				}
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001EBDC File Offset: 0x0001CFDC
		private int InsertData(string pv_sFilePath, byte[] pv_arrData)
		{
			SqlCommand sv_oCmd = new SqlCommand();
			bool flag = this.bIsExisted(Path.GetFileName(pv_sFilePath));
			int InsertData;
			if (flag)
			{
				InsertData = -1;
			}
			else
			{
				string sv_sSql = "INSERT INTO Sys_IMGANDICON (sFilePath,sFileName,Data) VALUES(@sFilePath,@sFileName,@Data)";
				try
				{
					SqlCommand cmd = new SqlCommand(sv_sSql, globalVariables.SqlConn);
					SqlCommand sqlCommand = cmd;
					sqlCommand.Parameters.Add(new SqlParameter("@sFilePath", SqlDbType.NVarChar)).Value = pv_sFilePath;
					sqlCommand.Parameters.Add(new SqlParameter("@sFileName", SqlDbType.NVarChar)).Value = pv_sFilePath.Substring(checked(pv_sFilePath.LastIndexOf("\\") + 1));
					sqlCommand.Parameters.Add(new SqlParameter("@Data", SqlDbType.Image)).Value = pv_arrData;
					sqlCommand.ExecuteNonQuery();
					SqlDataAdapter DA = new SqlDataAdapter("SELECT MAX(ID) from Sys_IMGANDICON", globalVariables.SqlConn);
					DataSet DS = new DataSet();
					DA.Fill(DS, "Sys_IMGANDICON");
					flag = (DS.Tables.Count > 0);
					if (flag)
					{
						bool flag2 = DS.Tables[0].Rows.Count > 0;
						if (flag2)
						{
							InsertData = Conversions.ToInteger(DS.Tables[0].Rows[0][0]);
						}
						else
						{
							InsertData = -1;
						}
					}
					else
					{
						InsertData = -1;
					}
				}
				catch (Exception ex)
				{
					InsertData = -1;
				}
			}
			return InsertData;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0001ED64 File Offset: 0x0001D164
		private bool bIsExisted(string pv_sFileName)
		{
			DataSet sv_oDS = new DataSet();
			bool bIsExisted;
			try
			{
				string sv_sSql = "SELECT * from Sys_IMGANDICON WHERE sFileName =N'" + pv_sFileName + "'";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(sv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_IMGANDICON");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExisted = true;
				}
				else
				{
					bIsExisted = false;
				}
			}
			catch (Exception ex)
			{
				bIsExisted = false;
			}
			return bIsExisted;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0001EDFC File Offset: 0x0001D1FC
		private void UpdateVerion()
		{
			frm_UpdateVersion sv_oForm = new frm_UpdateVersion();
			try
			{
				bool flag = this.grdList.VisibleRowCount > 0;
				if (flag)
				{
					sv_oForm.mv_intStatus = 0;
					sv_oForm.mv_intID = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 1]);
					sv_oForm.mv_intPatch = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 7]);
					sv_oForm.mv_intRar = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 6]);
					sv_oForm.mv_sDesc = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 9]);
					sv_oForm.mv_dblCapacity = Conversions.ToDouble(this.grdList[this.grdList.CurrentRowIndex, 5]);
					sv_oForm.mv_sFileName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 2]);
					sv_oForm.mv_sRarFileName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 3]);
					sv_oForm.mv_sFileVersion = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 4]);
					sv_oForm.ShowDialog();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0001EF78 File Offset: 0x0001D378
		public static void InsertVersion(string pv_sFileName, string pv_sRarFileName, string pv_sVersion, int pv_intRar, int pv_intPatch, int pv_dblCapacity, string pv_sDesc)
		{
			DataRow dr = frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].NewRow();
			DataRow dataRow = dr;
			dataRow["sFileName"] = pv_sFileName;
			dataRow["sRarFileName"] = pv_sRarFileName;
			dataRow["sVersion"] = pv_sVersion;
			dataRow["intRar"] = pv_intRar;
			dataRow["intPatch"] = pv_intPatch;
			dataRow["dblCapacity"] = pv_dblCapacity;
			dataRow["sDesc"] = pv_sDesc;
			frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].Rows.Add(dr);
			frm_ListImgsAndIcons.mv_DSImgAndIcon.Tables[0].AcceptChanges();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0001F040 File Offset: 0x0001D440
		public bool bDeleteImgAndIcon(int _ID)
		{
			SqlCommand sv_oCmd = new SqlCommand();
			string sv_sSql = "DELETE from Sys_IMGANDICON WHERE  ID=" + Conversions.ToString(_ID);
			bool bDeleteImgAndIcon;
			try
			{
				SqlCommand sqlCommand = sv_oCmd;
				sqlCommand.Connection = globalVariables.SqlConn;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sv_sSql;
				sqlCommand.ExecuteNonQuery();
				bDeleteImgAndIcon = true;
			}
			catch (Exception ex)
			{
				bDeleteImgAndIcon = false;
			}
			return bDeleteImgAndIcon;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001F0C4 File Offset: 0x0001D4C4
		private void frm_ListImgsAndIcons_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.F8;
			if (flag)
			{
				this.DeleteVersion();
			}
			else
			{
				flag = (keyCode == Keys.F4);
				if (flag)
				{
					this.InsertVerion();
				}
				else
				{
					flag = (keyCode == Keys.F6);
					if (flag)
					{
						this.UpdateVerion();
					}
					else
					{
						flag = (keyCode == Keys.I);
						if (flag)
						{
							bool flag2 = e.Modifiers == Keys.Control;
							if (flag2)
							{
								this.InsertVerion();
							}
						}
						else
						{
							bool flag2 = keyCode == Keys.U;
							if (flag2)
							{
								flag = (e.Modifiers == Keys.Control);
								if (flag)
								{
									this.UpdateVerion();
								}
							}
							else
							{
								flag2 = (keyCode == Keys.D);
								if (flag2)
								{
									flag = (e.Modifiers == Keys.Control);
									if (flag)
									{
										this.DeleteVersion();
									}
								}
								else
								{
									flag2 = (keyCode == Keys.Escape);
									if (flag2)
									{
										this.Close();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400011D RID: 285
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400011E RID: 286
		public static DataSet mv_DSImgAndIcon = new DataSet();

		// Token: 0x04000120 RID: 288
		[AccessedThroughProperty("StatusBar1")]
		private StatusBar _StatusBar1;

		// Token: 0x04000121 RID: 289
		[AccessedThroughProperty("ToolBar1")]
		private ToolBar _ToolBar1;

		// Token: 0x04000122 RID: 290
		[AccessedThroughProperty("grdList")]
		private DataGrid _grdList;

		// Token: 0x04000123 RID: 291
		[AccessedThroughProperty("ToolBarButton1")]
		private ToolBarButton _ToolBarButton1;

		// Token: 0x04000124 RID: 292
		[AccessedThroughProperty("ImageList1")]
		private ImageList _ImageList1;

		// Token: 0x04000125 RID: 293
		[AccessedThroughProperty("ToolBarButton6")]
		private ToolBarButton _ToolBarButton6;

		// Token: 0x04000126 RID: 294
		[AccessedThroughProperty("StatusBarPanel1")]
		private StatusBarPanel _StatusBarPanel1;

		// Token: 0x04000127 RID: 295
		[AccessedThroughProperty("StatusBarPanel5")]
		private StatusBarPanel _StatusBarPanel5;

		// Token: 0x04000128 RID: 296
		[AccessedThroughProperty("DataGridTextBoxColumn10")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn10;

		// Token: 0x04000129 RID: 297
		[AccessedThroughProperty("Sys_IMGANDICON")]
		private DataGridTableStyle _Sys_IMGANDICON;

		// Token: 0x0400012A RID: 298
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x0400012B RID: 299
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x0400012C RID: 300
		[AccessedThroughProperty("ToolBarButton2")]
		private ToolBarButton _ToolBarButton2;

		// Token: 0x0400012D RID: 301
		[AccessedThroughProperty("StatusBarPanel2")]
		private StatusBarPanel _StatusBarPanel2;

		// Token: 0x0400012E RID: 302
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;
	}
}
