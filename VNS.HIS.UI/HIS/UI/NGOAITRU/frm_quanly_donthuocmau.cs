using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x0200006C RID: 108
	public partial class frm_quanly_donthuocmau : Form
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x000FD50C File Offset: 0x000FB70C
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x000FD524 File Offset: 0x000FB724
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000FD530 File Offset: 0x000FB730
		public frm_quanly_donthuocmau()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.InitEvents();
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000FD5A4 File Offset: 0x000FB7A4
		private void InitEvents()
		{
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.MouseDoubleClick += this.grdList_MouseDoubleClick;
			this.cmdThemnhom.Click += this.cmdThemnhom_Click;
			this.cmdSuaNhom.Click += this.cmdSuaNhom_Click;
			this.cmdXoaNhom.Click += this.cmdXoaNhom_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_quanly_donthuocmau_Load;
			base.KeyDown += this.frm_quanly_donthuocmau_KeyDown;
			this.txtLoainhom._OnShowData += this.txtLoainhom__OnShowData;
			this.mnuDelete.Click += this.mnuDelete_Click;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000FD6B0 File Offset: 0x000FB8B0
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long num = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
					new Delete().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).Execute();
					this.grdAssignDetail.CurrentRow.Delete();
					this.grdAssignDetail.UpdateData();
					this.grdAssignDetail.Refresh();
					this.m_dtChitiet.AcceptChanges();
					this.ModifyCommand();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000FD77C File Offset: 0x000FB97C
		private bool IsValidDataXoaCLS_Selected()
		{
			bool result;
			if (!Utility.isValidGrid(this.grdAssignDetail))
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một chi tiết cận lâm sàng cần xóa khỏi nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
					SqlQuery sqlQuery = new Select().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucDonthuocmauChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Trong các thuốc bạn chọn xóa, có một số thuốc được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các  thuốc do chính bạn thêm vào nhóm để thực hiện xóa");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000FD858 File Offset: 0x000FBA58
		private void txtLoainhom__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoainhom.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoainhom.myCode;
				this.txtLoainhom.Init();
				this.txtLoainhom.SetCode(myCode);
				this.txtLoainhom.Focus();
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000FD8BB File Offset: 0x000FBABB
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.cmdSuaNhom.PerformClick();
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000FD8CC File Offset: 0x000FBACC
		private void TimKiemThongTin()
		{
			try
			{
				int value = Utility.Int32Dbnull(this.txtID.Text, -1);
				string text = Utility.DoTrim(this.txtManhom.Text);
				if (text == "")
				{
					text = "-1";
				}
				string text2 = Utility.DoTrim(this.txtTennhom.Text);
				if (text2 == "")
				{
					text2 = "-1";
				}
				string text3 = Utility.DoTrim(this.txtLoainhom.myCode);
				if (text3 == "")
				{
					text3 = "-1";
				}
				this.m_dtData = SPs.DmucTimkiemDonthuocmau(new int?(value), text2, text, text3, new byte?(this.loainhom), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), globalVariables.UserName).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", DmucDonthuocmau.Columns.TenDonthuoc);
				if (this.grdList.GetDataRows().Length <= 0)
				{
					this.m_dataDataRegExam.Rows.Clear();
				}
				this.UpdateGroup();
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000FDA98 File Offset: 0x000FBC98
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtData.AsEnumerable()
				group x by x.Field("ten_loaithuoc") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ten_loaithuoc"];
						GridEXGroup gridEXGroup = new GridEXGroup(column);
						gridEXGroup.GroupPrefix = "";
						this.grdList.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["ten_loaithuoc"];
					GridEXGroup gridEXGroup = new GridEXGroup(column);
					this.grdList.RootTable.Groups.Clear();
				}
				this.grdList.UpdateData();
				this.grdList.Refresh();
			}
			catch
			{
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000FDBE8 File Offset: 0x000FBDE8
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000FDBF2 File Offset: 0x000FBDF2
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000FDBFC File Offset: 0x000FBDFC
		private void frm_quanly_donthuocmau_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			this.txtLoainhom.Init();
			bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
			if (!flag)
			{
				flag = PropertyLib._AppProperties.GridView;
			}
			this.txtthuoc.GridView = flag;
			this.LoadAuCompleteThuoc();
			this.AllowTextChanged = true;
			this.TimKiemThongTin();
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000FDC70 File Offset: 0x000FBE70
		private void LoadAuCompleteThuoc()
		{
			this.txtthuoc.dtData = CommonLoadDuoc.LayThongTinThuoc("THUOC");
			this.txtthuoc.ChangeDataSource();
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000FDC94 File Offset: 0x000FBE94
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_dtChitiet = SPs.DmucLaychitietDonthuocmau(new int?(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucDonthuocmau.Columns.Id), -1))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitiet, false, true, "1=1", "stt_hienthi," + DmucThuoc.Columns.TenThuoc);
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000FDD48 File Offset: 0x000FBF48
		private void ModifyCommand()
		{
			this.cmdSuaNhom.Enabled = Utility.isValidGrid(this.grdList);
			this.cmdXoaNhom.Enabled = Utility.isValidGrid(this.grdList);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000FDD7C File Offset: 0x000FBF7C
		private void cmdThemnhom_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_donthuocmau frm_themmoi_donthuocmau = new frm_themmoi_donthuocmau(this.nhomchidinh);
				frm_themmoi_donthuocmau.m_eAction = action.Insert;
				frm_themmoi_donthuocmau.m_dtNhom = this.m_dtData;
				frm_themmoi_donthuocmau.grdList = this.grdList;
				frm_themmoi_donthuocmau._OnActionSuccess += this.frm__OnActionSuccess;
				frm_themmoi_donthuocmau.ShowDialog();
				if (!frm_themmoi_donthuocmau.m_blnCancel)
				{
					this.UpdateGroup();
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000FDE28 File Offset: 0x000FC028
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
			this.grdList_SelectionChanged(this.grdList, new EventArgs());
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000FDE44 File Offset: 0x000FC044
		private void cmdSuaNhom_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 nhóm chỉ định cận lâm sàng để sửa đổi");
				}
				else
				{
					frm_themmoi_donthuocmau frm_themmoi_donthuocmau = new frm_themmoi_donthuocmau(this.nhomchidinh);
					frm_themmoi_donthuocmau.txtId.Text = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucDonthuocmau.Columns.Id), -1).ToString();
					frm_themmoi_donthuocmau.m_eAction = action.Update;
					frm_themmoi_donthuocmau.m_dtNhom = this.m_dtData;
					frm_themmoi_donthuocmau.grdList = this.grdList;
					frm_themmoi_donthuocmau._OnActionSuccess += this.frm__OnActionSuccess;
					frm_themmoi_donthuocmau.ShowDialog();
					if (!frm_themmoi_donthuocmau.m_blnCancel)
					{
						this.UpdateGroup();
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.ModifyCommand();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000FDF40 File Offset: 0x000FC140
		private void cmdXoaKham_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdList))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất 1 nhóm chỉ định cần xóa");
			}
			else if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa nhóm chỉ định cận lâm sàng đang chọn không ?", "Thông báo", true))
			{
				int num = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucDonthuocmau.Columns.Id), -1);
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Delete().From(DmucDonthuocmau.Schema).Where(DmucDonthuocmau.Columns.Id).IsEqualTo(num).Execute();
						new Delete().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdNhom).IsEqualTo(num).Execute();
					}
					transactionScope.Complete();
				}
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000FE054 File Offset: 0x000FC254
		private void frm_quanly_donthuocmau_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemnhom.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdSuaNhom.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaNhom.PerformClick();
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000FE150 File Offset: 0x000FC350
		private void cmdXoaNhom_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 nhóm chỉ định cần xóa");
				}
				else
				{
					if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa nhóm chỉ định cận lâm sàng đang chọn không ?", "Thông báo", true))
					{
						int num = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucDonthuocmau.Columns.Id), -1);
						using (TransactionScope transactionScope = new TransactionScope())
						{
							using (new SharedDbConnectionScope())
							{
								new Delete().From(DmucDonthuocmau.Schema).Where(DmucDonthuocmau.Columns.Id).IsEqualTo(num).Execute();
								new Delete().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdNhom).IsEqualTo(num).Execute();
							}
							transactionScope.Complete();
							this.actionResult = ActionResult.Success;
						}
						switch (this.actionResult)
						{
						case ActionResult.Error:
							Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin", "Thông báo");
							break;
						case ActionResult.Success:
							try
							{
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Delete();
								this.grdList.CurrentRow.EndEdit();
								this.grdList.UpdateData();
								this.grdList_SelectionChanged(this.grdList, e);
							}
							catch
							{
							}
							this.m_dtData.AcceptChanges();
							this.UpdateGroup();
							break;
						}
					}
					this.ModifyCommand();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x000FE38C File Offset: 0x000FC58C
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x000FE396 File Offset: 0x000FC596
		private void grdList_AddingRecord(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000FE3A0 File Offset: 0x000FC5A0
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x04000DD3 RID: 3539
		private DataTable m_dtData = new DataTable();

		// Token: 0x04000DD4 RID: 3540
		private DataTable m_kieuKham;

		// Token: 0x04000DD5 RID: 3541
		private int Distance = 488;

		// Token: 0x04000DD6 RID: 3542
		private DataTable m_dtChitiet = null;

		// Token: 0x04000DD7 RID: 3543
		private byte loainhom = 0;

		// Token: 0x04000DD8 RID: 3544
		private string nhomchidinh = "";

		// Token: 0x04000DD9 RID: 3545
		private bool AllowTextChanged;

		// Token: 0x04000DDA RID: 3546
		private DataTable m_dataDataRegExam = new DataTable();

		// Token: 0x04000DDB RID: 3547
		private ActionResult actionResult;
	}
}
