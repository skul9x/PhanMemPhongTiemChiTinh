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
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000106 RID: 262
	public partial class frm_themmoi_doituongBHYT : Form
	{
		// Token: 0x06001B84 RID: 7044 RVA: 0x00363C64 File Offset: 0x00361E64
		public frm_themmoi_doituongBHYT()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00363CCC File Offset: 0x00361ECC
		private void frm_themmoi_doituongBHYT_Load(object sender, EventArgs e)
		{
			this.InitalData();
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
			if (this.em_Action == action.Insert)
			{
				this.txtintOrder.Value = ++Utility.DecimaltoDbnull(this._Query.GetMax(DmucDoituongbhyt.Columns.SttHthi), 0);
			}
			this.SetStatusMessage();
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00363D40 File Offset: 0x00361F40
		private void frm_themmoi_doituongBHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x00363DB0 File Offset: 0x00361FB0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00363DBA File Offset: 0x00361FBA
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x00363DC4 File Offset: 0x00361FC4
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				if (this.InValiData())
				{
					this.PerformActionInsert();
				}
				break;
			case action.Update:
				if (this.InValiData())
				{
					this.PerformActionUpdate();
				}
				break;
			}
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00363E14 File Offset: 0x00362014
		private void InitalData()
		{
			this.m_dtGroupInsurance = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBHYT", true);
			this.m_dtObjectType = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(0).ExecuteDataSet().Tables[0];
			DataBinding.BindData(this.cboInsuranceGroupID, this.m_dtGroupInsurance, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			DataBinding.BindData(this.cboObjectTypeID, this.m_dtObjectType, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
			DataTable dataSource = THU_VIEN_CHUNG.LayDulieuDanhmucChung("MAQUYENLOIBHYT", true);
			Utility.SetDataSourceForDataGridEx(this.chkMaQuyenLoi, dataSource, false, true, "1=1", "");
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x00364060 File Offset: 0x00362260
		private void PerformActionInsert()
		{
			try
			{
				string[] value = (from lox in this.chkMaQuyenLoi.GetCheckedRows().AsEnumerable<GridEXRow>()
				let y = Utility.sDbnull(lox.Cells[DmucChung.Columns.Ma].Value)
				select y).ToArray<string>();
				string text = string.Join(";", value);
				DmucDoituongbhyt dmucDoituongbhyt = new DmucDoituongbhyt();
				dmucDoituongbhyt.MaDoituongbhyt = Utility.sDbnull(this.txtInsObjectCode.Text, "");
				dmucDoituongbhyt.TenDoituongbhyt = this.txtInsObjectName.Text;
				dmucDoituongbhyt.MaNhombhyt = Utility.sDbnull(this.cboInsuranceGroupID.SelectedValue, -1);
				dmucDoituongbhyt.IdDoituongKcb = new short?(Utility.Int16Dbnull(this.cboObjectTypeID.SelectedValue, -1));
				dmucDoituongbhyt.SttHthi = Utility.Int16Dbnull(this.txtintOrder.Text);
				dmucDoituongbhyt.PhantramBhyt = new decimal?(Utility.DecimaltoDbnull(this.nmPercent.Value, 0));
				dmucDoituongbhyt.MotaThem = this.txtsDesc.Text;
				dmucDoituongbhyt.LaygiaChung = new byte?(Utility.Bool2byte(this.chkTinhgiachung.Checked));
				dmucDoituongbhyt.DanhsachQuyenloi = text;
				dmucDoituongbhyt.IsNew = true;
				dmucDoituongbhyt.Save();
				dmucDoituongbhyt.IdDoituongbhyt = Utility.Int16Dbnull(this._Query.GetMax(DmucDoituongbhyt.Columns.IdDoituongbhyt), -1);
				this.txtInsObject_ID.Text = Utility.sDbnull(dmucDoituongbhyt.IdDoituongbhyt);
				DmucDoituongbhyt dmucDoituongbhyt2 = ReadOnlyRecord<DmucDoituongbhyt>.FetchByID(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
				if (dmucDoituongbhyt2 != null)
				{
					DataRow dataRow = this.p_dtDataInsuranceObjects.NewRow();
					dataRow[DmucDoituongbhyt.Columns.IdDoituongbhyt] = Utility.Int32Dbnull(this._Query.GetMax(DmucDoituongbhyt.Columns.IdDoituongbhyt), -1);
					dataRow[DmucDoituongbhyt.Columns.MaDoituongbhyt] = this.txtInsObjectCode.Text;
					dataRow[DmucDoituongbhyt.Columns.TenDoituongbhyt] = Utility.sDbnull(this.txtInsObjectName.Text, "");
					dataRow[DmucDoituongbhyt.Columns.LaygiaChung] = Utility.Bool2byte(this.chkTinhgiachung.Checked);
					dataRow[DmucDoituongbhyt.Columns.IdDoituongKcb] = Utility.Int32Dbnull(this.cboObjectTypeID.SelectedValue, -1);
					dataRow[DmucDoituongbhyt.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
					dataRow[DmucDoituongbhyt.Columns.PhantramBhyt] = Utility.DecimaltoDbnull(this.nmPercent.Value, 0);
					dataRow[DmucDoituongbhyt.Columns.DanhsachQuyenloi] = text;
					dataRow["ten_nhombhyt"] = Utility.sDbnull(this.cboInsuranceGroupID.Text, "");
					dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = this.cboObjectTypeID.Text;
					dataRow[DmucDoituongbhyt.Columns.SttHthi] = this.txtintOrder.Text;
					this.p_dtDataInsuranceObjects.Rows.InsertAt(dataRow, 0);
					Utility.GonewRowJanus(this.grdList, DmucDoituongbhyt.Columns.IdDoituongbhyt, this.txtInsObject_ID.Text);
					this.em_Action = action.Insert;
					this.b_Cancel = true;
					base.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x00364410 File Offset: 0x00362610
		private void ResetControl()
		{
			try
			{
				this.txtInsObject_ID.Clear();
				this.txtInsObjectCode.Clear();
			}
			catch
			{
			}
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x0036449C File Offset: 0x0036269C
		private void PerformActionUpdate()
		{
			try
			{
				string[] value = (from lox in this.chkMaQuyenLoi.GetCheckedRows().AsEnumerable<GridEXRow>()
				let y = Utility.sDbnull(lox.Cells[DmucChung.Columns.Ma].Value)
				select y).ToArray<string>();
				string value2 = string.Join(";", value);
				int num = new Update(DmucDoituongbhyt.Schema).Set(DmucDoituongbhyt.Columns.DanhsachQuyenloi).EqualTo(value2).Set(DmucDoituongbhyt.Columns.MaDoituongbhyt).EqualTo(Utility.sDbnull(this.txtInsObjectCode.Text, "")).Set(DmucDoituongbhyt.Columns.TenDoituongbhyt).EqualTo(this.txtInsObjectName.Text).Set(DmucDoituongbhyt.Columns.SttHthi).EqualTo(Utility.Int16Dbnull(this.txtintOrder.Value, 1)).Set(DmucDoituongbhyt.Columns.IdDoituongKcb).EqualTo(Utility.Int16Dbnull(this.cboObjectTypeID.SelectedValue, -1)).Set(DmucDoituongbhyt.Columns.MotaThem).EqualTo(this.txtsDesc.Text).Set(DmucDoituongbhyt.Columns.LaygiaChung).EqualTo(Utility.Bool2byte(this.chkTinhgiachung.Checked)).Set(DmucDoituongbhyt.Columns.PhantramBhyt).EqualTo(Utility.DecimaltoDbnull(this.nmPercent.Value, 0)).Set(DmucDoituongbhyt.Columns.MaNhombhyt).EqualTo(Utility.sDbnull(this.cboInsuranceGroupID.SelectedValue, "-1")).Where(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsEqualTo(Utility.DecimaltoDbnull(this.txtInsObject_ID.Text, -1)).Execute();
				if (num > 0)
				{
					DataRow[] array = this.p_dtDataInsuranceObjects.Select(DmucDoituongbhyt.Columns.IdDoituongbhyt + "=" + Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
					if (array.GetLength(0) > 0)
					{
						array[0][DmucDoituongbhyt.Columns.MaNhombhyt] = Utility.sDbnull(this.cboInsuranceGroupID.SelectedValue, "-1");
						array[0][DmucDoituongbhyt.Columns.MaDoituongbhyt] = this.txtInsObjectCode.Text;
						array[0][DmucDoituongkcb.Columns.TenDoituongKcb] = this.cboObjectTypeID.Text;
						array[0][DmucDoituongbhyt.Columns.LaygiaChung] = Utility.Bool2byte(this.chkTinhgiachung.Checked);
						array[0][DmucDoituongbhyt.Columns.PhantramBhyt] = Utility.DecimaltoDbnull(this.nmPercent.Value, 0);
						array[0][DmucDoituongbhyt.Columns.TenDoituongbhyt] = Utility.sDbnull(this.txtInsObjectName.Text, "");
						array[0][DmucDoituongbhyt.Columns.SttHthi] = Utility.Int16Dbnull(this.txtintOrder.Text, 0);
						array[0][DmucDoituongbhyt.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
						array[0][DmucDoituongbhyt.Columns.IdDoituongKcb] = Utility.Int16Dbnull(this.cboObjectTypeID.SelectedValue, -1);
						array[0]["ten_nhombhyt"] = Utility.sDbnull(this.cboInsuranceGroupID.Text, "");
						array[0][DmucDoituongbhyt.Columns.DanhsachQuyenloi] = value2;
					}
					this.p_dtDataInsuranceObjects.AcceptChanges();
					this.b_Cancel = true;
					base.Close();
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

		// Token: 0x06001B8E RID: 7054 RVA: 0x003648A8 File Offset: 0x00362AA8
		private bool InValiData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtInsObjectCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtInsObjectCode, "Bạn phải nhập mã đối tượng tham gia bảo hiểm");
				this.txtInsObjectCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtInsObjectName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtInsObjectName, "Bạn phải nhập tên KCBBĐ");
				this.txtInsObjectName.Focus();
				result = false;
			}
			else if (this.cboObjectTypeID.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider4, this.cboObjectTypeID, "Bạn phải chọn nhóm đối tượng ");
				this.cboObjectTypeID.Focus();
				result = false;
			}
			else if (this.cboInsuranceGroupID.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboInsuranceGroupID, "Bạn phải chọn nhóm đối tượng bảo hiểm");
				this.cboInsuranceGroupID.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(this.nmPercent.Value) <= 0)
			{
				Utility.ShowMsg("Phần trăm (%) BH phải > 0", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				this.nmPercent.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(this.nmPercent.Value) > 100)
			{
				Utility.ShowMsg("Phần trăm (%) BH phải <= 100", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				this.nmPercent.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(this.txtInsObjectCode.Text);
				if (this.em_Action == action.Update)
				{
					sqlQuery.And(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsNotEqualTo(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã tham gia bảo hiểm", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
					this.txtInsObjectCode.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.TenDoituongbhyt).IsEqualTo(this.txtInsObjectName.Text);
					if (this.em_Action == action.Update)
					{
						sqlQuery2.And(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsNotEqualTo(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
					}
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Đã tồn tại tên đối tượng tham gia bảo hiểm này", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
						this.txtInsObjectName.Focus();
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00364B78 File Offset: 0x00362D78
		private void SetStatusMessage()
		{
			if (string.IsNullOrEmpty(this.txtInsObjectCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtInsObjectCode, "Bạn nhập mã tham gia bảo hiểm");
				this.txtInsObjectCode.Focus();
			}
			if (string.IsNullOrEmpty(this.txtInsObjectName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtInsObjectName, "Bạn nhập tên tham gia bảo hiểm");
				this.txtInsObjectName.Focus();
			}
			if (this.cboObjectTypeID.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboObjectTypeID, "Bạn chọn đối tượng");
				this.cboObjectTypeID.Focus();
			}
			if (this.cboInsuranceGroupID.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboInsuranceGroupID, "Bạn chọn nhóm đối tượng tham gia bảo hiểm");
				this.cboInsuranceGroupID.Focus();
			}
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x00364CAC File Offset: 0x00362EAC
		private void GetData()
		{
			DmucDoituongbhyt dmucDoituongbhyt = ReadOnlyRecord<DmucDoituongbhyt>.FetchByID(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
			if (dmucDoituongbhyt != null)
			{
				this.txtInsObjectCode.Text = dmucDoituongbhyt.MaDoituongbhyt;
				this.txtInsObjectName.Text = dmucDoituongbhyt.TenDoituongbhyt;
				this.chkTinhgiachung.Checked = Utility.Byte2Bool(dmucDoituongbhyt.LaygiaChung);
				this.txtsDesc.Text = dmucDoituongbhyt.MotaThem;
				this.txtintOrder.Text = dmucDoituongbhyt.SttHthi.ToString();
				this.cboObjectTypeID.SelectedIndex = Utility.GetSelectedIndex(this.cboObjectTypeID, dmucDoituongbhyt.IdDoituongKcb.ToString());
				this.cboInsuranceGroupID.SelectedIndex = Utility.GetSelectedIndex(this.cboInsuranceGroupID, dmucDoituongbhyt.MaNhombhyt.ToString());
				this.nmPercent.Value = Utility.Int32Dbnull(dmucDoituongbhyt.PhantramBhyt, 0);
				string text = Utility.sDbnull(dmucDoituongbhyt.DanhsachQuyenloi);
				string[] source = text.Split(new char[]
				{
					';'
				});
				GridEXRow[] dataRows = this.chkMaQuyenLoi.GetDataRows();
				for (int i = 0; i < dataRows.Length; i++)
				{
					GridEXRow gridExRow = dataRows[i];
					IEnumerable<string> source2 = from quyen in source.AsEnumerable<string>()
					where quyen == Utility.sDbnull(gridExRow.Cells[DmucChung.Columns.Ma].Value)
					select quyen;
					if (source2.Count<string>() > 0)
					{
						gridExRow.IsChecked = true;
					}
					else
					{
						gridExRow.IsChecked = false;
					}
				}
			}
		}

		// Token: 0x04002D09 RID: 11529
		public DataTable p_dtDataInsuranceObjects = new DataTable();

		// Token: 0x04002D0A RID: 11530
		public action em_Action = action.Insert;

		// Token: 0x04002D0B RID: 11531
		private DataTable m_dtGroupInsurance = new DataTable();

		// Token: 0x04002D0C RID: 11532
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002D0D RID: 11533
		public bool b_Cancel = false;

		// Token: 0x04002D0E RID: 11534
		private Query _Query = DmucDoituongbhyt.CreateQuery();

		// Token: 0x04002D0F RID: 11535
		public GridEX grdList;
	}
}
