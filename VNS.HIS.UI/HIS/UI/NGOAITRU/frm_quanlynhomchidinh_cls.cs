using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000C1 RID: 193
	public partial class frm_quanlynhomchidinh_cls : Form
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x001F1D30 File Offset: 0x001EFF30
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x001F1D48 File Offset: 0x001EFF48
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

		// Token: 0x06001016 RID: 4118 RVA: 0x001F1D54 File Offset: 0x001EFF54
		public frm_quanlynhomchidinh_cls(string nhomchidinh)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.nhomchidinh = nhomchidinh;
			this.loainhom = this.loainhom;
			this.InitEvents();
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x001F1E34 File Offset: 0x001F0034
		private void InitEvents()
		{
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.MouseDoubleClick += this.grdList_MouseDoubleClick;
			this.cmdThemnhom.Click += this.cmdThemnhom_Click;
			this.cmdSuaNhom.Click += this.cmdSuaNhom_Click;
			this.cmdXoaNhom.Click += this.cmdXoaNhom_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_quanlynhomchidinh_cls_Load;
			base.KeyDown += this.frm_quanlynhomchidinh_cls_KeyDown;
			this.txtLoainhom._OnShowData += this.txtLoainhom__OnShowData;
			this.mnuDelete.Click += this.mnuDelete_Click;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x001F1F40 File Offset: 0x001F0140
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long idChitiet = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
					this._KCB_CHIDINH_CANLAMSANG.XoaCLSChitietKhoinhom(idChitiet);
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

		// Token: 0x06001019 RID: 4121 RVA: 0x001F1FEC File Offset: 0x001F01EC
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
					int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
					SqlQuery sqlQuery = new Select().From(DmucNhomcanlamsangChitiet.Schema).Where(DmucNhomcanlamsangChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucNhomcanlamsangChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Trong các dịch vụ cận lâm sàng bạn chọn xóa, có một số dịch vụ được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các dịch vụ do chính bạn thêm vào nhóm để thực hiện xóa");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x001F20CC File Offset: 0x001F02CC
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

		// Token: 0x0600101B RID: 4123 RVA: 0x001F212F File Offset: 0x001F032F
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.cmdSuaNhom.PerformClick();
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x001F2140 File Offset: 0x001F0340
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
				this.m_dtData = this._KCB_CHIDINH_CANLAMSANG.DmucTimkiemNhomchidinhCls(new int?(value), text2, text, text3, this.loainhom, new int?(Utility.Int32Dbnull(this.txtDmucDichvuCLS.MyID, -1)), globalVariables.UserName);
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", DmucNhomcanlamsang.Columns.TenNhom);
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

		// Token: 0x0600101D RID: 4125 RVA: 0x001F2300 File Offset: 0x001F0500
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtData.AsEnumerable()
				group x by x.Field("ten_loainhom") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ten_loainhom"];
						GridEXGroup gridEXGroup = new GridEXGroup(column);
						gridEXGroup.GroupPrefix = "";
						this.grdList.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["ten_loainhom"];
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

		// Token: 0x0600101E RID: 4126 RVA: 0x001F2450 File Offset: 0x001F0650
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x001F245A File Offset: 0x001F065A
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x001F2464 File Offset: 0x001F0664
		private void frm_quanlynhomchidinh_cls_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			this.txtLoainhom.Init();
			DataTable dataTable = SPs.DmucLaydanhmucDichvuclsChitiet(new int?(-1), new int?(-1)).GetDataSet().Tables[0];
			this.txtDmucDichvuCLS.Init(dataTable, new List<string>
			{
				VDmucDichvuclsChitiet.Columns.IdChitietdichvu,
				VDmucDichvuclsChitiet.Columns.MaChitietdichvu,
				VDmucDichvuclsChitiet.Columns.TenChitietdichvu
			});
			this.AllowTextChanged = true;
			this.TimKiemThongTin();
			this.m_blnHasloaded = true;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x001F24F4 File Offset: 0x001F06F4
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_dtChitiet = this._KCB_CHIDINH_CANLAMSANG.DmucLaychitietNhomchidinhCls(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucNhomcanlamsang.Columns.Id), -1));
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitiet, false, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x001F259C File Offset: 0x001F079C
		private void ModifyCommand()
		{
			this.cmdSuaNhom.Enabled = Utility.isValidGrid(this.grdList);
			this.cmdXoaNhom.Enabled = Utility.isValidGrid(this.grdList);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x001F25D0 File Offset: 0x001F07D0
		private void cmdThemnhom_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_nhomcls frm_themmoi_nhomcls = new frm_themmoi_nhomcls(this.nhomchidinh);
				frm_themmoi_nhomcls.m_eAction = action.Insert;
				frm_themmoi_nhomcls.m_dtNhom = this.m_dtData;
				frm_themmoi_nhomcls.grdList = this.grdList;
				frm_themmoi_nhomcls._OnActionSuccess += this.frm__OnActionSuccess;
				frm_themmoi_nhomcls.ShowDialog();
				if (!frm_themmoi_nhomcls.m_blnCancel)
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

		// Token: 0x06001024 RID: 4132 RVA: 0x001F267C File Offset: 0x001F087C
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
			this.grdList_SelectionChanged(this.grdList, new EventArgs());
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x001F2698 File Offset: 0x001F0898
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
					frm_themmoi_nhomcls frm_themmoi_nhomcls = new frm_themmoi_nhomcls(this.nhomchidinh);
					frm_themmoi_nhomcls.txtId.Text = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucNhomcanlamsang.Columns.Id), -1).ToString();
					frm_themmoi_nhomcls.m_eAction = action.Update;
					frm_themmoi_nhomcls.m_dtNhom = this.m_dtData;
					frm_themmoi_nhomcls.grdList = this.grdList;
					frm_themmoi_nhomcls._OnActionSuccess += this.frm__OnActionSuccess;
					frm_themmoi_nhomcls.ShowDialog();
					if (!frm_themmoi_nhomcls.m_blnCancel)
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

		// Token: 0x06001026 RID: 4134 RVA: 0x001F2794 File Offset: 0x001F0994
		private void cmdXoaKham_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdList))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất 1 nhóm chỉ định cần xóa");
			}
			else if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa nhóm chỉ định cận lâm sàng đang chọn không ?", "Thông báo", true))
			{
				this._KCB_CHIDINH_CANLAMSANG.Xoanhom(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucNhomcanlamsang.Columns.Id), -1));
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x001F2800 File Offset: 0x001F0A00
		private void frm_quanlynhomchidinh_cls_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001028 RID: 4136 RVA: 0x001F28FC File Offset: 0x001F0AFC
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
						switch (this._KCB_CHIDINH_CANLAMSANG.Xoanhom(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DmucNhomcanlamsang.Columns.Id), -1)))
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

		// Token: 0x06001029 RID: 4137 RVA: 0x001F2A74 File Offset: 0x001F0C74
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x001F2A7E File Offset: 0x001F0C7E
		private void grdList_AddingRecord(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x001F2A88 File Offset: 0x001F0C88
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x04001B1D RID: 6941
		private KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04001B1E RID: 6942
		private DataTable m_dtExamTypeRelationList = new DataTable();

		// Token: 0x04001B1F RID: 6943
		private DataTable m_dtData = new DataTable();

		// Token: 0x04001B20 RID: 6944
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04001B21 RID: 6945
		private DataTable m_kieuKham;

		// Token: 0x04001B22 RID: 6946
		private DataTable m_dtChiDinhCLS = new DataTable();

		// Token: 0x04001B23 RID: 6947
		private int Distance = 488;

		// Token: 0x04001B24 RID: 6948
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistanceTiepDonf.txt", new object[0]));

		// Token: 0x04001B25 RID: 6949
		private bool m_blnHasloaded = false;

		// Token: 0x04001B26 RID: 6950
		private DataTable m_dtChitiet = null;

		// Token: 0x04001B27 RID: 6951
		private byte loainhom = 0;

		// Token: 0x04001B28 RID: 6952
		private string nhomchidinh = "";

		// Token: 0x04001B29 RID: 6953
		private bool AllowTextChanged;

		// Token: 0x04001B2A RID: 6954
		private DataTable m_dataDataRegExam = new DataTable();
	}
}
