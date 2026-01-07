using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000108 RID: 264
	public partial class frm_dmuc_doituongBHYT : Form
	{
		// Token: 0x06001BB4 RID: 7092 RVA: 0x00369204 File Offset: 0x00367404
		public frm_dmuc_doituongBHYT()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			base.KeyDown += this.frm_ListDisease_KeyDown;
			this.grd_Insurance_Objects.SelectionChanged += this.grd_Insurance_Objects_SelectionChanged;
			this.grdQhe.UpdatingCell += this.grdQhe_UpdatingCell;
			this.InitEvents();
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x003692C8 File Offset: 0x003674C8
		private void grdQhe_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grd_Insurance_Objects))
				{
					string text = Utility.sDbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.MaDoituongbhyt].Value, "");
					if (e.Column.Key == QheDautheQloiBhyt.Columns.MaQloi)
					{
						string val = e.InitialValue.ToString();
						string text2 = e.Value.ToString();
						int num = Utility.Int32Dbnull(e.Value);
						if (this.dtQhe.Select(string.Concat(new string[]
						{
							QheDautheQloiBhyt.Columns.MaDoituongbhyt,
							"='",
							text,
							"' AND ",
							QheDautheQloiBhyt.Columns.MaQloi,
							"=",
							text2
						})).Length > 0)
						{
							Utility.ShowMsg(string.Format("Mã đầu thẻ BHYT: {0} với mã quyền lợi: {1} đã có. Bạn cần nhập mã quyền lợi khác", text, text2));
							e.Cancel = true;
							return;
						}
						new Update(QheDautheQloiBhyt.Schema).Set(QheDautheQloiBhyt.Columns.MaQloi).EqualTo(text2).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(text).And(QheDautheQloiBhyt.Columns.MaQloi).IsEqualTo(val).Execute();
						this.dtQhe.AcceptChanges();
						this.grdQhe.Refetch();
					}
					if (e.Column.Key == QheDautheQloiBhyt.Columns.PhantramBhyt)
					{
						string val2 = Utility.sDbnull(this.grdQhe.CurrentRow.Cells[QheDautheQloiBhyt.Columns.MaQloi].Value, "");
						int num = Utility.Int32Dbnull(e.Value);
						new Update(QheDautheQloiBhyt.Schema).Set(QheDautheQloiBhyt.Columns.PhantramBhyt).EqualTo(num).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(text).And(QheDautheQloiBhyt.Columns.MaQloi).IsEqualTo(val2).Execute();
						this.dtQhe.AcceptChanges();
						this.grdQhe.Refetch();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0036951C File Offset: 0x0036771C
		private void InitEvents()
		{
			this.cmdInsert.Click += this.cmdInsert_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdXoaquyenloi.Click += this.cmdXoaquyenloi_Click;
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x00369574 File Offset: 0x00367774
		private string getCheckedvalue(GridEX grd, string fieldName)
		{
			string text = "";
			string result;
			try
			{
				foreach (GridEXRow gridEXRow in grd.GetCheckedRows())
				{
					text = text + Utility.sDbnull(gridEXRow.Cells[fieldName].Value, "") + ",";
				}
				if (text != "")
				{
					text = text.Substring(0, text.Length - 1);
				}
				result = text;
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x0036961C File Offset: 0x0036781C
		private void cmdXoaquyenloi_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grd_Insurance_Objects) && Utility.isValidGrid(this.grdQhe) && this.grdQhe.GetCheckedRows().Length > 0)
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa danh mục quyền lợi đang chọn?", "Xác nhận xóa", true))
				{
					string checkedvalue = this.getCheckedvalue(this.grdQhe, QheDautheQloiBhyt.Columns.MaQloi);
					SPs.QheXoaqhedoituongbhytMaquyenloi(Utility.GetValueFromGridColumn(this.grd_Insurance_Objects, DmucDoituongbhyt.Columns.MaDoituongbhyt), checkedvalue).Execute();
					this.grd_Insurance_Objects_SelectionChanged(this.grd_Insurance_Objects, e);
				}
			}
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x003696B6 File Offset: 0x003678B6
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x003696B9 File Offset: 0x003678B9
		private void cmdSave_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x003696BC File Offset: 0x003678BC
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grd_Insurance_Objects))
			{
				if (new frm_ChonQloiBHYT(Utility.GetValueFromGridColumn(this.grd_Insurance_Objects, DmucDoituongbhyt.Columns.MaDoituongbhyt))
				{
					m_dtqhe = this.dtQhe
				}.ShowDialog() == DialogResult.OK)
				{
					this.grd_Insurance_Objects_SelectionChanged(this.grd_Insurance_Objects, e);
				}
			}
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00369720 File Offset: 0x00367920
		private void InitData()
		{
			this.m_dtGroupInsurance = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBHYT", true);
			this.m_dtObjectType = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(0).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombox(this.cboGroupInsurance, this.m_dtGroupInsurance, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			DataBinding.BindDataCombox(this.cboObjectType_ID, this.m_dtObjectType, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x003697B4 File Offset: 0x003679B4
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = Utility.isValidGrid(this.grd_Insurance_Objects);
				this.cmdDelete.Enabled = Utility.isValidGrid(this.grd_Insurance_Objects);
				this.cmdSaveAll.Enabled = (Utility.isValidGrid(this.grd_Insurance_Objects) && Utility.isValidGrid(this.grdQhe));
				this.cmdInsert.Enabled = Utility.isValidGrid(this.grd_Insurance_Objects);
				this.cmdXoaquyenloi.Enabled = (Utility.isValidGrid(this.grd_Insurance_Objects) && Utility.isValidGrid(this.grdQhe));
				this.cmdSave.Enabled = (Utility.isValidGrid(this.grd_Insurance_Objects) && Utility.isValidGrid(this.grdQhe));
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x0036989C File Offset: 0x00367A9C
		private void Search()
		{
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucDoituongbhyt.Schema);
				sqlQuery.Where("1=1");
				if (!string.IsNullOrEmpty(this.txtInsObject_Code.Text))
				{
					sqlQuery.And(VDmucDoituongbhyt.Columns.MaDoituongbhyt).Like("%" + this.txtInsObject_Code.Text + "%");
				}
				if (!string.IsNullOrEmpty(this.txtDieaseName.Text))
				{
					sqlQuery.And(VDmucDoituongbhyt.Columns.TenDoituongbhyt).Like("%" + this.txtDieaseName.Text + "%");
				}
				if (this.cboObjectType_ID.SelectedIndex > 0)
				{
					sqlQuery.And(VDmucDoituongbhyt.Columns.IdDoituongKcb).IsEqualTo(Utility.Int32Dbnull(this.cboObjectType_ID.SelectedValue, -1));
				}
				if (this.cboGroupInsurance.SelectedIndex > 0)
				{
					sqlQuery.And(VDmucDoituongbhyt.Columns.MaNhombhyt).IsEqualTo(Utility.sDbnull(this.cboGroupInsurance.SelectedValue, "-1"));
				}
				sqlQuery.OrderAsc(new string[]
				{
					VDmucDoituongbhyt.Columns.SttHthi
				});
				this.m_dtInsurance = sqlQuery.ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grd_Insurance_Objects, this.m_dtInsurance, true, true, "", "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x00369A3C File Offset: 0x00367C3C
		private void frm_ListDisease_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x00369AFF File Offset: 0x00367CFF
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x00369B09 File Offset: 0x00367D09
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x00369B1A File Offset: 0x00367D1A
		private void frm_dmuc_doituongBHYT_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x00369B34 File Offset: 0x00367D34
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.grd_Insurance_Objects.CurrentRow != null)
			{
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin bản ghi đang chọn hay không", "Thông báo", true))
				{
					int num = Utility.Int32Dbnull(this.grd_Insurance_Objects.GetValue(DmucDoituongbhyt.Columns.IdDoituongbhyt), -1);
					int num2 = new Delete().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsEqualTo(num).Execute();
					if (num2 > 0)
					{
						this.grd_Insurance_Objects.CurrentRow.Delete();
						this.grd_Insurance_Objects.UpdateData();
						this.grd_Insurance_Objects.Refresh();
						this.m_dtInsurance.AcceptChanges();
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình xóa thông tin");
					}
				}
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x00369C0C File Offset: 0x00367E0C
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_doituongBHYT frm_themmoi_doituongBHYT = new frm_themmoi_doituongBHYT();
				frm_themmoi_doituongBHYT.grdList = this.grd_Insurance_Objects;
				frm_themmoi_doituongBHYT.em_Action = action.Insert;
				frm_themmoi_doituongBHYT.p_dtDataInsuranceObjects = this.m_dtInsurance;
				frm_themmoi_doituongBHYT.ShowDialog();
				if (frm_themmoi_doituongBHYT.b_Cancel)
				{
					this.b_Cancel = frm_themmoi_doituongBHYT.b_Cancel;
					this.InsObjectCode = Utility.sDbnull(frm_themmoi_doituongBHYT.txtInsObjectCode.Text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x00369C94 File Offset: 0x00367E94
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_doituongBHYT frm_themmoi_doituongBHYT = new frm_themmoi_doituongBHYT();
				frm_themmoi_doituongBHYT.grdList = this.grd_Insurance_Objects;
				frm_themmoi_doituongBHYT.em_Action = action.Update;
				frm_themmoi_doituongBHYT.p_dtDataInsuranceObjects = this.m_dtInsurance;
				frm_themmoi_doituongBHYT.txtInsObject_ID.Text = Utility.Int32Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.IdDoituongbhyt].Value, -1).ToString();
				frm_themmoi_doituongBHYT.ShowDialog();
				if (frm_themmoi_doituongBHYT.b_Cancel)
				{
					this.b_Cancel = frm_themmoi_doituongBHYT.b_Cancel;
					this.InsObjectCode = Utility.sDbnull(frm_themmoi_doituongBHYT.txtInsObjectCode.Text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x00369D58 File Offset: 0x00367F58
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in this.m_dtInsurance.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					new Update(DmucDoituongbhyt.Schema).Set(DmucDoituongbhyt.Columns.PhantramBhyt).EqualTo(Utility.DecimaltoDbnull(dataRow[DmucDoituongbhyt.Columns.PhantramBhyt])).Set(DmucDoituongbhyt.Columns.MaDoituongbhyt).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.MaDoituongbhyt])).Set(DmucDoituongbhyt.Columns.TenDoituongbhyt).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.TenDoituongbhyt])).Set(DmucDoituongbhyt.Columns.MotaThem).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.MotaThem])).Where(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsEqualTo(Utility.Int32Dbnull(dataRow[DmucDoituongbhyt.Columns.IdDoituongbhyt])).Execute();
				}
				Utility.ShowMsg("Cập nhập thành công");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin");
			}
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00369EC0 File Offset: 0x003680C0
		private void grd_Insurance_Objects_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				this.LoadDataQhe();
				this.ModifyCommand();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00369EF8 File Offset: 0x003680F8
		private void LoadDataQhe()
		{
			try
			{
				if (Utility.isValidGrid(this.grd_Insurance_Objects))
				{
					string val = Utility.sDbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.MaDoituongbhyt].Value, "");
					this.dtQhe = new Select().From(QheDautheQloiBhyt.Schema).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(val).ExecuteDataSet().Tables[0];
					this.grdQhe.DataSource = this.dtQhe;
				}
				else
				{
					this.grdQhe.DataSource = null;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00369FB8 File Offset: 0x003681B8
		private void grd_Insurance_Objects_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				int num = new Update(DmucDoituongbhyt.Schema).Set(DmucDoituongbhyt.Columns.MaDoituongbhyt).EqualTo(Utility.sDbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.MaDoituongbhyt].Value, "")).Set(DmucDoituongbhyt.Columns.TenDoituongbhyt).EqualTo(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.TenDoituongbhyt].Value).Set(DmucDoituongbhyt.Columns.SttHthi).EqualTo(Utility.Int16Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.SttHthi].Value, 1)).Set(DmucDoituongbhyt.Columns.MotaThem).EqualTo(this.grd_Insurance_Objects.CurrentRow.Cells[KcbDonthuocChitiet.Columns.MotaThem].Value).Set(DmucDoituongbhyt.Columns.PhantramBhyt).EqualTo(Utility.DecimaltoDbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.PhantramBhyt].Value, 0)).Where(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsEqualTo(Utility.DecimaltoDbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.IdDoituongbhyt].Value, -1)).Execute();
				if (num > 0)
				{
					this.grd_Insurance_Objects.UpdateData();
					this.grd_Insurance_Objects.Refresh();
					this.m_dtInsurance.AcceptChanges();
					Utility.ShowMsg("Bạn thực hiện cập nhập thông tin thành công");
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình cập nhập dữ liệu");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0036A198 File Offset: 0x00368398
		private void grd_Insurance_Objects_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			object obj = new object();
			if (e.Column.Key == DmucDoituongbhyt.Columns.PhantramBhyt)
			{
				obj = e.Value;
				if (!Numbers.IsNumber(Utility.sDbnull(obj)))
				{
					e.Cancel = true;
					Utility.ShowMsg("Chỉ được phép nhập số");
				}
				else if (Utility.Int32Dbnull(obj) > 100 || Utility.Int32Dbnull(obj) < 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Giá trị nhập vào phải nằm trong khoảng 0-100");
				}
			}
			else if (e.Column.Key == DmucDoituongbhyt.Columns.MaDoituongbhyt)
			{
				obj = e.Value;
				SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(Utility.sDbnull(obj)).And(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsNotEqualTo(Utility.Int32Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.IdDoituongbhyt].Value, -1));
				if (string.IsNullOrEmpty(Utility.sDbnull(obj)))
				{
					e.Cancel = true;
					Utility.ShowMsg("Mã tham gia bảo hiểm không được để trống", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
				else if (sqlQuery.GetRecordCount() > 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Đã tồn tại mã tham gia bảo hiểm", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
			}
			else if (e.Column.Key == DmucDoituongbhyt.Columns.TenDoituongbhyt)
			{
				obj = e.Value;
				SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.TenDoituongbhyt).IsEqualTo(Utility.sDbnull(obj)).And(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsNotEqualTo(Utility.Int32Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDoituongbhyt.Columns.IdDoituongbhyt].Value, -1));
				if (string.IsNullOrEmpty(Utility.sDbnull(obj)))
				{
					e.Cancel = true;
					Utility.ShowMsg("Tên đối tượng tham gia bảo hiểm không được để trống", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
				else if (sqlQuery.GetRecordCount() > 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Đã tồn tại tên đối tượng tham gia bảo hiểm này", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x04002D6B RID: 11627
		private DataTable m_dtInsurance = new DataTable();

		// Token: 0x04002D6C RID: 11628
		private DataTable m_dtGroupInsurance = new DataTable();

		// Token: 0x04002D6D RID: 11629
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002D6E RID: 11630
		private action m_enAction = action.FirstOrFinished;

		// Token: 0x04002D6F RID: 11631
		public bool b_Cancel = false;

		// Token: 0x04002D70 RID: 11632
		public string InsObjectCode = "";

		// Token: 0x04002D71 RID: 11633
		private DataTable dtQhe = new DataTable();
	}
}
