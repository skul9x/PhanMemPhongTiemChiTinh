using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000078 RID: 120
	public partial class frm_ChonQloiBHYT : Form
	{
		// Token: 0x060007EB RID: 2027 RVA: 0x00110318 File Offset: 0x0010E518
		public frm_ChonQloiBHYT(string ma_doituongbhyt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.ma_doituongbhyt = ma_doituongbhyt;
			this.cmdAccept.Click += this.cmdAccept_Click;
			this.cmdClose.Click += this.cmdClose_Click;
			this.lblTitle.Text = "CHỌN QUYỀN LỢI BHYT CHO MÃ ĐẦU THẺ" + ma_doituongbhyt.ToUpper();
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x001103EE File Offset: 0x0010E5EE
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00110400 File Offset: 0x0010E600
		private void frm_ChonQloiBHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdAccept.PerformClick();
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00110454 File Offset: 0x0010E654
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMsg, "", true);
			if (this.isValidData())
			{
				this.SaveData();
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00110488 File Offset: 0x0010E688
		private bool isValidData()
		{
			bool result;
			try
			{
				bool flag = true;
				foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
				{
					flag = false;
					int num = Utility.Int32Dbnull(gridEXRow.Cells[QheDautheQloiBhyt.Columns.PhantramBhyt].Value, -1);
					string str = Utility.sDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value, "");
					if (num < 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần nhập phần trăm BHYT cho mã quyền lợi =" + str, true);
						return false;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Bạn cần chọn ít nhất một mã quyền lợi trước khi lưu");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00110574 File Offset: 0x0010E774
		private void SaveData()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
				{
					DataRow dataRow = this.m_dtqhe.NewRow();
					dataRow[QheDautheQloiBhyt.Columns.MaDoituongbhyt] = this.ma_doituongbhyt;
					dataRow[QheDautheQloiBhyt.Columns.MaQloi] = Utility.sDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value, "");
					dataRow[QheDautheQloiBhyt.Columns.PhantramBhyt] = Utility.Int32Dbnull(gridEXRow.Cells[QheDautheQloiBhyt.Columns.PhantramBhyt].Value, 0);
					this.m_dtqhe.Rows.Add(dataRow);
					new QheDautheQloiBhyt
					{
						MaDoituongbhyt = this.ma_doituongbhyt,
						MaQloi = Utility.ByteDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value, ""),
						PhantramBhyt = Utility.Int16Dbnull(gridEXRow.Cells[QheDautheQloiBhyt.Columns.PhantramBhyt].Value, 0),
						IsNew = true
					}.Save();
					this.m_blnCancel = false;
				}
				this.m_dtqhe.AcceptChanges();
				base.DialogResult = DialogResult.OK;
				base.Close();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00110704 File Offset: 0x0010E904
		private void LoadData()
		{
			try
			{
				this.m_dtObjectType = THU_VIEN_CHUNG.LayDulieuDanhmucChung("MAQUYENLOIBHYT", true);
				if (!this.m_dtObjectType.Columns.Contains(QheDautheQloiBhyt.Columns.PhantramBhyt))
				{
					Utility.AddColumToDataTable(ref this.m_dtObjectType, QheDautheQloiBhyt.Columns.PhantramBhyt, typeof(short));
				}
				foreach (object obj in this.m_dtqhe.DefaultView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					DataRow[] array = this.m_dtObjectType.Select(DmucChung.Columns.Ma + "='" + Utility.sDbnull(dataRowView[QheDautheQloiBhyt.Columns.MaQloi], "-1") + "'");
					if (array.GetLength(0) > 0)
					{
						this.m_dtObjectType.Rows.Remove(array[0]);
						this.m_dtObjectType.AcceptChanges();
					}
				}
				this.grdList.DataSource = this.m_dtObjectType;
			}
			catch
			{
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0011085C File Offset: 0x0010EA5C
		private void frm_ChonQloiBHYT_Load(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00110868 File Offset: 0x0010EA68
		private void chkCheckAllorNone_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkCheckAllorNone.Checked)
			{
				this.grdList.CheckAllRecords();
			}
			else
			{
				this.grdList.UnCheckAllRecords();
			}
		}

		// Token: 0x04000F1F RID: 3871
		public DataTable m_dtqhe = new DataTable();

		// Token: 0x04000F20 RID: 3872
		public decimal Original_Price = 0m;

		// Token: 0x04000F21 RID: 3873
		public int DetailService = -1;

		// Token: 0x04000F22 RID: 3874
		public string MaGoiDV = "";

		// Token: 0x04000F23 RID: 3875
		public bool m_blnCancel = true;

		// Token: 0x04000F24 RID: 3876
		public enObjectType _enObjectType = enObjectType.DichvuCLS;

		// Token: 0x04000F25 RID: 3877
		public string MaKhoaTHIEN = "";

		// Token: 0x04000F26 RID: 3878
		private string ma_doituongbhyt = "";

		// Token: 0x04000F27 RID: 3879
		private DataTable m_dtObjectType = new DataTable();
	}
}
