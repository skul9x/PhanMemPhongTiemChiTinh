using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.Utilities.UserControls;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000107 RID: 263
	public partial class frm_dmuc_doituongkcb : Form
	{
		// Token: 0x06001B97 RID: 7063 RVA: 0x00365F68 File Offset: 0x00364168
		public frm_dmuc_doituongkcb()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.m_Query = DmucDoituongkcb.CreateQuery();
			this.InitEvents();
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00365FF0 File Offset: 0x003641F0
		private void InitEvents()
		{
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdInsert.Click += this.cmdInsert_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			base.Load += this.frmMeasureUnitList_Load;
			this.txtPos.KeyPress += this.txtPos_KeyPress;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x003660EC File Offset: 0x003642EC
		private bool IsValidData()
		{
			this.errorProvider1.Clear();
			bool result;
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				this.errorProvider1.SetError(this.txtID, "Bạn cần nhập mã loại đối tượng.");
				this.txtID.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(Utility.DoTrim(this.txtObjectCode.Text));
				if (this.m_enAction == action.Update)
				{
					sqlQuery.And(DmucDoituongkcb.Columns.IdDoituongKcb).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					this.errorProvider1.SetError(this.txtObjectCode, "Đã tồn tại đối tượng có mã " + Utility.DoTrim(this.txtObjectCode.Text) + ". Mời bạn nhập mã khác");
					this.txtObjectCode.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtName.Text))
				{
					this.errorProvider1.SetError(this.txtName, "Bạn cần nhập tên loại đối tượng.");
					this.txtName.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x0036624C File Offset: 0x0036444C
		private void SetControlStatus()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
			{
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtDesc);
				this.txtObjectCode.Enabled = true;
				this.txtDiscountCorrectLine.Enabled = true;
				this.txtDiscountDiscorrectLine.Enabled = true;
				this.txtDiscountCorrectLine.Clear();
				this.txtDiscountDiscorrectLine.Clear();
				this.chkThanhtoantruockhikham.Enabled = true;
				this.chkAutoPayment.Enabled = true;
				this.chkLaygiathuocquanhe.Enabled = true;
				this.txtPos.Clear();
				this.txtName.Clear();
				this.txtDesc.Clear();
				this.chkLaygiathuocquanhe.Checked = false;
				this.chkThanhtoantruockhikham.Checked = false;
				this.chkAutoPayment.Checked = false;
				short num = Utility.Int16Dbnull(DmucDoituongkcb.CreateQuery().GetMax(DmucDoituongkcb.Columns.SttHthi), 0);
				num += 1;
				this.txtPos.Text = num.ToString();
				this.m_shtOldPos = Convert.ToInt16(this.txtPos.Text);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this.m_blnAllowCurrentCellChangedOnGridView = false;
				this.txtID.Text = "Tự sinh";
				this.txtPos.Focus();
				break;
			}
			case action.Update:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtDesc);
				this.txtObjectCode.Enabled = true;
				this.txtDiscountCorrectLine.Enabled = true;
				this.txtDiscountDiscorrectLine.Enabled = true;
				this.chkLaygiathuocquanhe.Enabled = true;
				this.chkThanhtoantruockhikham.Enabled = true;
				this.chkAutoPayment.Enabled = true;
				this.m_shtOldPos = Utility.Int16Dbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.SttHthi), 0);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this.m_blnAllowCurrentCellChangedOnGridView = false;
				this.txtPos.Focus();
				break;
			case action.FirstOrFinished:
				Utility.DisabledTextBox(this.txtID);
				Utility.DisabledTextBox(this.txtName);
				Utility.DisabledTextBox(this.txtDesc);
				Utility.DisabledTextBox(this.txtPos);
				this.txtObjectCode.Enabled = false;
				this.txtDiscountCorrectLine.Enabled = false;
				this.txtDiscountDiscorrectLine.Enabled = false;
				this.chkThanhtoantruockhikham.Enabled = false;
				this.chkLaygiathuocquanhe.Enabled = false;
				this.chkAutoPayment.Enabled = false;
				this.cmdInsert.Enabled = true;
				this.cmdUpdate.Enabled = (this.grdList.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdList.RowCount > 0);
				this.cmdSave.Enabled = false;
				this.chkLaygiathuocquanhe.Checked = false;
				this.chkThanhtoantruockhikham.Checked = false;
				this.chkAutoPayment.Checked = false;
				this.cmdClose.Text = "Thoát";
				this.m_blnAllowCurrentCellChangedOnGridView = true;
				this.grdList_CurrentCellChanged(this.grdList, new EventArgs());
				this.cmdInsert.Focus();
				break;
			}
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x0036664B File Offset: 0x0036484B
		private void GetObject()
		{
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x00366650 File Offset: 0x00364850
		private void PerformInsertAction()
		{
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbController().FetchByQuery(this.m_Query.AddWhere(DmucDoituongkcb.Columns.TenDoituongKcb, this.txtName.Text.Trim().ToUpper()));
			if (dmucDoituongkcbCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có đối tượng có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.txtName.Focus();
					this.m_Query = DmucDoituongkcb.CreateQuery();
					return;
				}
			}
			this.m_Query = DmucDoituongkcb.CreateQuery();
			int num = (int)this.CreateObjectType();
			if (num > 0)
			{
				this.ProcessData(num);
				this.m_enAction = action.FirstOrFinished;
				Utility.GotoNewRowJanus(this.grdList, DmucDoituongkcb.Columns.IdLoaidoituongKcb, num.ToString());
				Utility.ShowMsg("Thêm mới dữ liệu thành công!");
				this.SetControlStatus();
				base.Activate();
			}
			else
			{
				Utility.ShowMsg("Thêm mới không thành công. Mời bạn xem lại");
			}
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00366754 File Offset: 0x00364954
		private short CreateObjectType()
		{
			short result;
			try
			{
				DmucDoituongkcb dmucDoituongkcb = new DmucDoituongkcb();
				if (this.m_enAction == action.Update)
				{
					dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdDoituongKcb).IsEqualTo(Utility.Int16Dbnull(this.txtID.Text, -1)).ExecuteSingle<DmucDoituongkcb>();
				}
				dmucDoituongkcb.MaDoituongKcb = this.txtObjectCode.Text;
				dmucDoituongkcb.TenDoituongKcb = Utility.GetValue(this.txtName.Text, false);
				dmucDoituongkcb.IdLoaidoituongKcb = Utility.ByteDbnull(this.cboLoaidoituong.SelectedIndex, 0);
				dmucDoituongkcb.PhantramDungtuyen = Utility.DecimaltoDbnull(this.txtDiscountCorrectLine.Value, 0);
				dmucDoituongkcb.PhantramTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtDiscountDiscorrectLine.Value, 0));
				dmucDoituongkcb.SttHthi = Convert.ToInt16(this.txtPos.Text);
				dmucDoituongkcb.GiathuocQuanhe = new byte?(this.chkLaygiathuocquanhe.Checked ? 1 : 0);
				dmucDoituongkcb.ThanhtoanTruockhikham = new byte?(Utility.Bool2byte(this.chkThanhtoantruockhikham.Checked));
				dmucDoituongkcb.TudongThanhtoan = new byte?(Utility.Bool2byte(this.chkAutoPayment.Checked));
				dmucDoituongkcb.MotaThem = Utility.sDbnull(this.txtDesc.Text, "");
				if (this.m_enAction == action.Update)
				{
					dmucDoituongkcb.MarkOld();
					dmucDoituongkcb.IsNew = false;
				}
				else
				{
					dmucDoituongkcb.IsNew = true;
				}
				dmucDoituongkcb.Save();
				result = dmucDoituongkcb.IdDoituongKcb;
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00366938 File Offset: 0x00364B38
		private void PerformUpdateAction()
		{
			this.m_Query = DmucDoituongkcb.CreateQuery();
			int num = Convert.ToInt32(this.txtID.Text);
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbController().FetchByQuery(this.m_Query.AddWhere(DmucDoituongkcb.Columns.TenDoituongKcb, Comparison.Equals, this.txtName.Text.Trim().ToUpper()).AND(DmucDoituongkcb.Columns.IdDoituongKcb, Comparison.NotEquals, num));
			if (dmucDoituongkcbCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có đối tượng có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					return;
				}
			}
			int num2 = (int)this.CreateObjectType();
			if (num2 > -1)
			{
				this.m_DataSource.Sort(DmucDoituongkcb.Columns.SttHthi, true);
				this.ProcessData1();
				this.m_enAction = action.FirstOrFinished;
				Utility.GotoNewRowJanus(this.grdList, DmucDoituongkcb.Columns.IdLoaidoituongKcb, this.txtID.Text.Trim());
				this.SetControlStatus();
				Utility.ShowMsg("Cập nhật dữ liệu thành công.");
			}
			else
			{
				Utility.ShowMsg("Bạn gặp lỗi trong quá trình cập  nhập", "Thông báo");
			}
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x00366A64 File Offset: 0x00364C64
		private void ProcessData(int v_intObjectTypeID)
		{
			DataRow dataRow = this.dsTable.NewRow();
			dataRow[DmucDoituongkcb.Columns.MotaThem] = Utility.sDbnull(this.txtDesc.Text, "");
			dataRow[DmucDoituongkcb.Columns.SttHthi] = Convert.ToInt16(this.txtPos.Text);
			dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = Utility.sDbnull(this.txtName.Text, "");
			dataRow[DmucDoituongkcb.Columns.PhantramDungtuyen] = Utility.DecimaltoDbnull(this.txtDiscountCorrectLine.Value, 0);
			dataRow[DmucDoituongkcb.Columns.PhantramTraituyen] = Utility.DecimaltoDbnull(this.txtDiscountDiscorrectLine.Value, 0);
			dataRow[DmucDoituongkcb.Columns.MaDoituongKcb] = Utility.sDbnull(this.txtObjectCode.Text, "");
			dataRow[DmucDoituongkcb.Columns.IdLoaidoituongKcb] = Utility.ByteDbnull(this.cboLoaidoituong.SelectedIndex, 0);
			dataRow[DmucDoituongkcb.Columns.IdDoituongKcb] = v_intObjectTypeID;
			dataRow[DmucDoituongkcb.Columns.GiathuocQuanhe] = Utility.Bool2byte(this.chkLaygiathuocquanhe.Checked);
			dataRow[DmucDoituongkcb.Columns.TudongThanhtoan] = Utility.Bool2byte(this.chkAutoPayment.Checked);
			dataRow[DmucDoituongkcb.Columns.ThanhtoanTruockhikham] = Utility.Bool2byte(this.chkThanhtoantruockhikham.Checked);
			this.dsTable.Rows.Add(dataRow);
			this.dsTable.AcceptChanges();
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x00366C1C File Offset: 0x00364E1C
		private void ProcessData1()
		{
			foreach (object obj in this.dsTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[DmucDoituongkcb.Columns.IdDoituongKcb].ToString() == this.txtID.Text)
				{
					dataRow[DmucDoituongkcb.Columns.MotaThem] = Utility.sDbnull(this.txtDesc.Text, "");
					dataRow[DmucDoituongkcb.Columns.SttHthi] = Convert.ToInt16(this.txtPos.Text);
					dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = Utility.sDbnull(this.txtName.Text, "");
					dataRow[DmucDoituongkcb.Columns.PhantramDungtuyen] = Utility.DecimaltoDbnull(this.txtDiscountCorrectLine.Value, 0);
					dataRow[DmucDoituongkcb.Columns.PhantramTraituyen] = Utility.DecimaltoDbnull(this.txtDiscountDiscorrectLine.Value, 0);
					dataRow[DmucDoituongkcb.Columns.MaDoituongKcb] = Utility.sDbnull(this.txtObjectCode.Text, "");
					dataRow[DmucDoituongkcb.Columns.IdLoaidoituongKcb] = Utility.ByteDbnull(this.cboLoaidoituong.SelectedIndex, 0);
					dataRow[DmucDoituongkcb.Columns.GiathuocQuanhe] = Utility.Bool2byte(this.chkLaygiathuocquanhe.Checked);
					dataRow[DmucDoituongkcb.Columns.TudongThanhtoan] = Utility.Bool2byte(this.chkAutoPayment.Checked);
					dataRow[DmucDoituongkcb.Columns.ThanhtoanTruockhikham] = Utility.Bool2byte(this.chkThanhtoantruockhikham.Checked);
					break;
				}
			}
			this.dsTable.AcceptChanges();
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00366E38 File Offset: 0x00365038
		private void PerformDeleteAction()
		{
			if (Utility.AcceptQuestion("Bạn có muốn xóa đối tượng đang chọn hay không?", "Xác nhận xóa", true))
			{
				int num = Convert.ToInt32(this.txtID.Text.Trim());
				KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdDoituongKcb).IsEqualTo(num).ExecuteSingle<KcbLuotkham>();
				if (kcbLuotkham != null)
				{
					Utility.ShowMsg("Đối tượng KCB này đã được sử dụng trong bảng khác nên bạn không thể xóa");
				}
				else
				{
					QheDoituongDichvucl qheDoituongDichvucl = new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdDoituongKcb).IsEqualTo(num).ExecuteSingle<QheDoituongDichvucl>();
					if (qheDoituongDichvucl != null)
					{
						Utility.ShowMsg("Đối tượng KCB này đã được sử dụng trong bảng khác nên bạn không thể xóa");
					}
					else
					{
						QheDoituongThuoc qheDoituongThuoc = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdDoituongKcb).IsEqualTo(num).ExecuteSingle<QheDoituongThuoc>();
						if (qheDoituongThuoc != null)
						{
							Utility.ShowMsg("Đối tượng KCB này đã được sử dụng trong bảng khác nên bạn không thể xóa");
						}
						else
						{
							DataRow[] array = this.dsTable.Select(DmucDoituongkcb.Columns.IdDoituongKcb + "=" + num);
							int num2 = new Delete().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.IdDoituongKcbColumn).IsEqualTo(num).Execute();
							if (num2 > 0)
							{
								array[0].Delete();
								this.m_enAction = action.FirstOrFinished;
								this.SetControlStatus();
								Utility.ShowMsg("Đã xóa đối tượng có mã: " + num + " ra khỏi hệ thống.");
							}
							else
							{
								Utility.ShowMsg("Lỗi khi xóa ");
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00366FE8 File Offset: 0x003651E8
		private void PerformAction()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
				if (!this.IsValidData())
				{
					return;
				}
				this.PerformInsertAction();
				break;
			case action.Update:
				if (!this.IsValidData())
				{
					return;
				}
				this.PerformUpdateAction();
				break;
			case action.Delete:
				this.PerformDeleteAction();
				break;
			}
			this.grdList.Refresh();
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00367054 File Offset: 0x00365254
		private void GetData()
		{
			this.dsTable = new Select().From(DmucDoituongkcb.Schema).ExecuteDataSet().Tables[0];
			this.dsTable.DefaultView.Sort = DmucDoituongkcb.Columns.SttHthi;
			Utility.SetDataSourceForDataGridEx(this.grdList, this.dsTable, true, true, "1=1", DmucDoituongkcb.Columns.SttHthi);
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x003670BB File Offset: 0x003652BB
		private void frmMeasureUnitList_Load(object sender, EventArgs e)
		{
			this.cboLoaidoituong.SelectedIndex = 0;
			this.GetData();
			this.m_blnLoaded = true;
			this.grdList_CurrentCellChanged(this.grdList, e);
			this.m_enAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x003670F8 File Offset: 0x003652F8
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded && this.m_blnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
				{
					this.txtID.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.IdDoituongKcb), "-1");
					this.txtName.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.TenDoituongKcb), "");
					this.txtPos.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.SttHthi));
					this.txtDesc.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.MotaThem));
					this.txtDiscountCorrectLine.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.PhantramDungtuyen));
					this.txtDiscountDiscorrectLine.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.PhantramTraituyen));
					this.txtObjectCode.Text = Utility.sDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.MaDoituongKcb), "");
					this.chkLaygiathuocquanhe.Checked = (Utility.ByteDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.GiathuocQuanhe), 0) == 1);
					this.chkThanhtoantruockhikham.Checked = (Utility.ByteDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.ThanhtoanTruockhikham), 0) == 1);
					this.chkAutoPayment.Checked = (Utility.ByteDbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.TudongThanhtoan), 0) == 1);
					this.cboLoaidoituong.SelectedIndex = Utility.Int32Dbnull(this.grdList.GetValue(DmucDoituongkcb.Columns.IdLoaidoituongKcb), 0);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x00367318 File Offset: 0x00365518
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			if (this.m_blnLoaded && this.m_blnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && !this.m_blnCallFromMenu)
			{
				this.GetObject();
			}
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00367368 File Offset: 0x00365568
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			this.grdList_DoubleClick(this.grdList, new EventArgs());
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x0036737D File Offset: 0x0036557D
		private void txtPos_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = Utility.NumbersOnly(e.KeyChar, this.txtPos);
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00367398 File Offset: 0x00365598
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Insert;
			this.SetControlStatus();
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x003673A9 File Offset: 0x003655A9
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Update;
			this.SetControlStatus();
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x003673BA File Offset: 0x003655BA
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Delete;
			this.PerformAction();
			this.m_enAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x003673DC File Offset: 0x003655DC
		private void cmdClose_Click(object sender, EventArgs e)
		{
			if (this.cmdClose.Text.Trim().ToUpper() == "THOÁT")
			{
				base.Close();
			}
			else
			{
				this.m_enAction = action.FirstOrFinished;
				this.SetControlStatus();
			}
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x00367429 File Offset: 0x00365629
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00367434 File Offset: 0x00365634
		private void frm_dmuc_doituongkcb_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.N && this.cmdInsert.Enabled)
			{
				this.cmdInsert.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.S && this.cmdSave.Enabled)
			{
				this.cmdSave.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C && this.cmdUpdate.Enabled)
			{
				this.cmdUpdate.PerformClick();
			}
			if (e.KeyCode == Keys.Escape && this.cmdClose.Enabled)
			{
				this.cmdClose.PerformClick();
			}
			if (e.KeyCode == Keys.Delete && this.cmdDelete.Enabled)
			{
				this.cmdDelete.PerformClick();
			}
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x00367545 File Offset: 0x00365745
		private void GroupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x00367548 File Offset: 0x00365748
		private void txtInsurance_Level_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00367552 File Offset: 0x00365752
		private void frm_dmuc_doituongkcb_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x04002D2E RID: 11566
		public bool m_blnCancel = true;

		// Token: 0x04002D2F RID: 11567
		public bool m_blnCallFromMenu = true;

		// Token: 0x04002D30 RID: 11568
		public DmucDoituongkcb m_objObjectReturn = null;

		// Token: 0x04002D31 RID: 11569
		private string AssName = "";

		// Token: 0x04002D32 RID: 11570
		private DmucDoituongkcbCollection m_DataSource = new DmucDoituongkcbCollection();

		// Token: 0x04002D33 RID: 11571
		private bool m_blnAllowCurrentCellChangedOnGridView = true;

		// Token: 0x04002D34 RID: 11572
		private action m_enAction;

		// Token: 0x04002D35 RID: 11573
		private DataTable dsTable = new DataTable();

		// Token: 0x04002D36 RID: 11574
		private bool m_blnLoaded = false;

		// Token: 0x04002D37 RID: 11575
		private short m_shtOldPos = 0;

		// Token: 0x04002D38 RID: 11576
		private Query m_Query;

		// Token: 0x04002D4A RID: 11594
		private DataGridViewTextBoxColumn colObjectType_ID;

		// Token: 0x04002D4B RID: 11595
		private DataGridViewTextBoxColumn colObjectType_Name;

		// Token: 0x04002D4C RID: 11596
		private DataGridViewTextBoxColumn colsHospital_fee;
	}
}
