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
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.HinhAnh
{
	// Token: 0x02000066 RID: 102
	public partial class frm_DynamicSetup : Form
	{
		// Token: 0x060006D2 RID: 1746 RVA: 0x000F41C4 File Offset: 0x000F23C4
		public frm_DynamicSetup()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Config();
			base.Load += this.frm_DynamicSetup_Load;
			base.KeyDown += this.frm_DynamicSetup_KeyDown;
			base.FormClosing += this.frm_DynamicSetup_FormClosing;
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdList.UpdatingCell += this.grdList_UpdatingCell;
			this.grdList.DeletingRecords += this.grdList_DeletingRecords;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdConfig.Click += this.cmdConfig_Click;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000F42D0 File Offset: 0x000F24D0
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._DynamicInputProperties);
			frm_Properties.ShowDialog();
			this.Config();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000F42F7 File Offset: 0x000F24F7
		private void Config()
		{
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000F42FC File Offset: 0x000F24FC
		private void frm_DynamicSetup_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.hasDeleted)
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000F4320 File Offset: 0x000F2520
		private void grdList_DeletingRecords(object sender, CancelEventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, DynamicField.Columns.Id), -1);
				if (num > 0)
				{
					ActiveRecord<DynamicField>.Delete(num);
					this.hasDeleted = true;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000F4384 File Offset: 0x000F2584
		private void frm_DynamicSetup_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x000F4434 File Offset: 0x000F2634
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				IEnumerable<GridEXRow> source = from p in this.grdList.GetDataRows().AsEnumerable<GridEXRow>()
				where p != this.grdList.CurrentRow && Utility.sDbnull(p.Cells[DynamicField.Columns.Ma], "") == e.Value
				select p;
				if (source.Count<GridEXRow>() > 0)
				{
					Utility.ShowMsg("Mã này đã tồn tại, bạn cần nhập mã khác!");
					e.Cancel = true;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000F44C8 File Offset: 0x000F26C8
		private void frm_DynamicSetup_Load(object sender, EventArgs e)
		{
			this.LoadData();
			Utility.focusCell(this.grdList, DynamicField.Columns.Ma);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000F44E4 File Offset: 0x000F26E4
		private void LoadData()
		{
			try
			{
				if (this.objDichvuchitiet == null)
				{
					Utility.ShowMsg("Không xác định được danh mục dịch vụ CĐHA. Bạn cần kiểm tra lại danh mục hệ thống");
					this.cmdSave.Enabled = false;
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this.GetDynamicFieldsValues(), true, true, "1=1", "Stt_hthi");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x000F4554 File Offset: 0x000F2754
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				List<DynamicField> list = new List<DynamicField>();
				foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
				{
					DynamicField dynamicField;
					if (Utility.Int32Dbnull(gridEXRow.Cells[DynamicField.Columns.Id].Value, -1) > 0)
					{
						dynamicField = ReadOnlyRecord<DynamicField>.FetchByID(Utility.Int32Dbnull(gridEXRow.Cells[DynamicField.Columns.Id].Value, -1));
						dynamicField.IsNew = false;
						dynamicField.MarkOld();
					}
					else
					{
						dynamicField = new DynamicField();
						dynamicField.IsNew = true;
					}
					dynamicField.Id = Utility.Int32Dbnull(gridEXRow.Cells[DynamicField.Columns.Id].Value, -1);
					dynamicField.IdDichvuchitiet = new int?(this.objDichvuchitiet.IdChitietdichvu);
					dynamicField.MaDoc = this.MafileDoc;
					dynamicField.Ma = Utility.sDbnull(gridEXRow.Cells[DynamicField.Columns.Ma].Value, "-1");
					dynamicField.Mota = Utility.sDbnull(gridEXRow.Cells[DynamicField.Columns.Mota].Value, "-1");
					dynamicField.Stt = new short?(Utility.Int16Dbnull(gridEXRow.Cells[DynamicField.Columns.Stt].Value, 0));
					dynamicField.Rtxt = new byte?(Utility.ByteDbnull(gridEXRow.Cells[DynamicField.Columns.Rtxt].Value, 0));
					dynamicField.TopLabel = new byte?(Utility.ByteDbnull(gridEXRow.Cells[DynamicField.Columns.TopLabel].Value, 0));
					dynamicField.Bodypart = this.objDichvuchitiet.Bodypart;
					dynamicField.Viewposition = this.objDichvuchitiet.ViewPosition;
					list.Add(dynamicField);
				}
				ActionResult actionResult = this.UpdateDynamicFields(list);
				if (actionResult == ActionResult.Success)
				{
					base.DialogResult = DialogResult.OK;
					this.LoadData();
					Utility.focusCell(this.grdList, DynamicField.Columns.Ma);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x000F47BC File Offset: 0x000F29BC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x000F47D0 File Offset: 0x000F29D0
		public DataTable GetDynamicFieldsValues()
		{
			DataTable result;
			try
			{
				result = SPs.HinhanhGetDynamicFieldsValues(new int?(this.objDichvuchitiet.IdChitietdichvu), this.MafileDoc, this.objDichvuchitiet.Bodypart, this.objDichvuchitiet.ViewPosition, new long?(this.ImageID), new long?(this.Id_chidinhchitiet)).GetDataSet().Tables[0];
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x000F4854 File Offset: 0x000F2A54
		public ActionResult UpdateDynamicFields(List<DynamicField> lstFields)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (DynamicField dynamicField in lstFields)
						{
							if (dynamicField.Id > 0)
							{
								dynamicField.MarkOld();
								dynamicField.IsNew = false;
								dynamicField.Save();
							}
							else
							{
								dynamicField.IsNew = true;
								dynamicField.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000D2A RID: 3370
		public DmucDichvuclsChitiet objDichvuchitiet = null;

		// Token: 0x04000D2B RID: 3371
		public long ImageID = -1L;

		// Token: 0x04000D2C RID: 3372
		public long Id_chidinhchitiet = -1L;

		// Token: 0x04000D2D RID: 3373
		public string MafileDoc = "-1";

		// Token: 0x04000D2E RID: 3374
		private bool hasDeleted = false;
	}
}
