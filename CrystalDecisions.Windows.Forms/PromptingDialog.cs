using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000037 RID: 55
	public partial class PromptingDialog : CommonForm
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x000129F6 File Offset: 0x000119F6
		public PromptingDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00012A50 File Offset: 0x00011A50
		private void InitDateTimePicker(DateTimePicker dtp, ComboBox cbo, DateTimePickerFormat format, EventHandler eventHandler)
		{
			if (format == DateTimePickerFormat.Long)
			{
			}
			if (cbo == null)
			{
			}
			dtp.Visible = false;
			dtp.CalendarForeColor = SystemColors.WindowText;
			dtp.Checked = true;
			dtp.ForeColor = SystemColors.WindowText;
			dtp.BackColor = SystemColors.Window;
			dtp.ValueChanged += eventHandler.Invoke;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00012AC0 File Offset: 0x00011AC0
		private void FormatDateTimePicker(DateTimePicker dtp, ComboBox cbo, ParameterValueKind valueType, ParameterValueKind cboType)
		{
			DateTimePickerFormat format = DateTimePickerFormat.Short;
			Size size = cbo.Size;
			Point location = cbo.Location;
			if (this.IsDate(valueType))
			{
				format = DateTimePickerFormat.Short;
			}
			else if (this.IsTime(valueType))
			{
				format = DateTimePickerFormat.Time;
				dtp.ShowUpDown = true;
			}
			else if (this.IsDatetime(valueType))
			{
				size.Width = Convert.ToInt32((double)size.Width * 0.65);
				if (cboType == ParameterValueKind.TimeParameter)
				{
					location.X += size.Width + 1;
					format = DateTimePickerFormat.Time;
					dtp.ShowUpDown = true;
				}
			}
			dtp.Location = location;
			dtp.Size = size;
			dtp.TabIndex = cbo.TabIndex;
			dtp.Format = format;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00013CE0 File Offset: 0x00012CE0
		private void SetDialogTitle()
		{
			string @string = CRViewerSys.GetString("IDS_PROMPTPARAM_DLGTITLE");
			int count = this.m_paramInfos.Count;
			int num = this.m_currentIndex + 1;
			this.Text = string.Format(@string, num, count);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00013D28 File Offset: 0x00012D28
		private void SetDialogSubtitle(ParameterFieldInfo paramFld)
		{
			int num = 0;
			if (paramFld.EnableAllowMultipleValue)
			{
				num |= 1;
			}
			DiscreteOrRangeKind discreteOrRangeKind = paramFld.DiscreteOrRangeKind;
			if (discreteOrRangeKind == DiscreteOrRangeKind.DiscreteValue)
			{
				num |= 32;
			}
			else if (discreteOrRangeKind == DiscreteOrRangeKind.RangeValue)
			{
				num |= 64;
			}
			else if (discreteOrRangeKind == DiscreteOrRangeKind.DiscreteAndRangeValue)
			{
				num |= 32;
				num |= 64;
			}
			if (paramFld.EnableAllowEditingDefaultValue)
			{
				num |= 8;
			}
			if (paramFld.DefaultValues.Count > 0)
			{
				num |= 16;
			}
			string name = null;
			int num2 = num;
			if (num2 <= 73)
			{
				if (num2 <= 49)
				{
					switch (num2)
					{
					case 40:
						name = "IDS_SINGLE_DISCRETE_EDIT";
						break;
					case 41:
						name = "IDS_MULTIPLE_DISCRETE_EDIT";
						break;
					default:
						switch (num2)
						{
						case 48:
							name = "IDS_SINGLE_DISCRETE_PICK";
							break;
						case 49:
							name = "IDS_MULTIPLE_DISCRETE_PICK";
							break;
						}
						break;
					}
				}
				else
				{
					switch (num2)
					{
					case 56:
						name = "IDS_SINGLE_DISCRETE_EDIT_AND_PICK";
						break;
					case 57:
						name = "IDS_MULTIPLE_DISCRETE_EDIT_AND_PICK";
						break;
					default:
						switch (num2)
						{
						case 72:
							name = "IDS_SINGLE_RANGE_EDIT";
							break;
						case 73:
							name = "IDS_MULTIPLE_RANGE_EDIT";
							break;
						}
						break;
					}
				}
			}
			else if (num2 <= 89)
			{
				switch (num2)
				{
				case 80:
					name = "IDS_SINGLE_RANGE_PICK";
					break;
				case 81:
					name = "IDS_MULTIPLE_RANGE_PICK";
					break;
				default:
					switch (num2)
					{
					case 88:
						name = "IDS_SINGLE_RANGE_EDIT_AND_PICK";
						break;
					case 89:
						name = "IDS_MULTIPLE_RANGE_EDIT_AND_PICK";
						break;
					}
					break;
				}
			}
			else if (num2 != 105)
			{
				if (num2 != 113)
				{
					if (num2 == 121)
					{
						name = "IDS_MULTIPLE_BOTH_EDIT_AND_PICK";
					}
				}
				else
				{
					name = "IDS_MULTIPLE_BOTH_PICK";
				}
			}
			else
			{
				name = "IDS_MULTIPLE_BOTH_EDIT";
			}
			this.lblSubtitle.Text = CRViewerSys.GetString(name);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00013EF0 File Offset: 0x00012EF0
		private void SetPromptText(ParameterFieldInfo paramFld)
		{
			string text = paramFld.PromptText;
			if (paramFld.RangeLimitEnabled())
			{
				text += "\r\n";
				object arg = paramFld.FormatParameterValue(paramFld.MinimumValue);
				object arg2 = paramFld.FormatParameterValue(paramFld.MaximumValue);
				string name = string.Empty;
				if (paramFld.ParameterValueKind == ParameterValueKind.StringParameter)
				{
					name = "IDS_PROMPT_RANGE_STRING2";
				}
				else
				{
					name = "IDS_PROMPT_RANGE2";
				}
				text = string.Format(CRViewerSys.GetString(name), arg, arg2);
			}
			this.lblPromptText.Text = text;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00013F80 File Offset: 0x00012F80
		public int DoModal(IWin32Window owner, ParameterFields parameterFieldInfo)
		{
			if (parameterFieldInfo != null && parameterFieldInfo.Count > 0)
			{
				this.m_savedParamInfos = parameterFieldInfo;
				this.m_paramInfos = new ParameterFieldsInfos();
				this.m_promptParamsToSavedParams.Clear();
				for (int i = 0; i < this.m_savedParamInfos.Count; i++)
				{
					ParameterField parameterField = this.m_savedParamInfos[i];
					if (parameterField.CurrentValues.Count <= 0)
					{
						ParameterField parameterField2 = new ParameterFieldInfo(parameterField);
						this.m_paramInfos.Add(parameterField2);
						this.m_promptParamsToSavedParams.Add(i);
					}
				}
				if (this.m_paramInfos.Count == 0)
				{
					return 1;
				}
				this.m_currentIndex = 0;
				this.UpdateControls(true);
				base.StartPosition = FormStartPosition.CenterParent;
				base.ShowDialog(owner);
			}
			return this.m_exitCode;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00014078 File Offset: 0x00013078
		private void btnNextorFinish_Click(object sender, EventArgs e)
		{
			if (this.UpdateData(true))
			{
				if (!this.IsLastItem(this.m_currentIndex))
				{
					this.m_currentIndex++;
					this.UpdateControls(false);
				}
				else
				{
					if (this.UpdateUserData())
					{
						this.m_exitCode = 1;
					}
					base.Close();
				}
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000140E0 File Offset: 0x000130E0
		private void btnBack_Click(object sender, EventArgs e)
		{
			if (this.UpdateData(false))
			{
				if (!this.IsFirstItem(this.m_currentIndex))
				{
					this.m_currentIndex--;
					this.UpdateControls(true);
				}
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00014124 File Offset: 0x00013124
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.m_exitCode = -1;
			base.Close();
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00014135 File Offset: 0x00013135
		private void cboDefaultValues_TextChanged(object sender, EventArgs e)
		{
			this.EnableControls();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001413F File Offset: 0x0001313F
		private void txtPassword_TextChanged(object sender, EventArgs e)
		{
			this.EnableControls();
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00014149 File Offset: 0x00013149
		private void cboRngStart_TextChanged(object sender, EventArgs e)
		{
			this.EnableControls();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00014153 File Offset: 0x00013153
		private void cboRngEnd_TextChanged(object sender, EventArgs e)
		{
			this.EnableControls();
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00014160 File Offset: 0x00013160
		private void btnDefaultValues_Click(object sender, EventArgs e)
		{
			object obj = null;
			int selectedIndex = this.cboDefaultValues.SelectedIndex;
			if (selectedIndex < 0)
			{
				obj = this.CurrentParameterField.Validate(this.cboDefaultValues.Text, true);
				if (obj == null)
				{
					this.cboDefaultValues.Focus();
					return;
				}
				int num = this.FindDefaultValueIndex(this.cboDefaultValues.Items, obj);
				if (num > -1)
				{
					this.cboDefaultValues.SelectedIndex = num;
					if (this.CurrentParameterField.Validate(this.cboDefaultValues.Items[this.cboDefaultValues.SelectedIndex], true))
					{
						obj = this.cboDefaultValues.SelectedItem;
					}
				}
			}
			else if (this.CurrentParameterField.Validate(this.cboDefaultValues.Items[this.cboDefaultValues.SelectedIndex], true))
			{
				obj = this.cboDefaultValues.SelectedItem;
			}
			if (this.AddDiscreteValue(this.CurrentParameterField, obj, true))
			{
				ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
				if (obj is ParameterFieldValueInfo)
				{
					parameterDiscreteValue.Value = ((ParameterFieldValueInfo)obj).Value;
					this.AdvanceCombo(this.cboDefaultValues, ((ParameterFieldValueInfo)obj).Text);
				}
				else
				{
					parameterDiscreteValue.Value = obj;
					this.AdvanceCombo(this.cboDefaultValues, this.CurrentParameterField.FormatParameterValue(obj));
				}
				this.CurrentParameterField.CurrentValues.Add(parameterDiscreteValue);
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00014308 File Offset: 0x00013308
		private void btnRngSelect_Click(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			object obj = null;
			object obj2 = null;
			string startText = string.Empty;
			string endText = string.Empty;
			if (!currentParameterField.IsNoLowerLimit())
			{
				int selectedIndex = this.cboRngStart.SelectedIndex;
				startText = this.cboRngStart.Text;
				if (selectedIndex < 0)
				{
					obj = currentParameterField.Validate(this.cboRngStart.Text, true);
					if (obj == null)
					{
						this.cboRngStart.Focus();
						return;
					}
					int num = this.FindDefaultValueIndex(this.cboRngStart.Items, obj);
					if (num > -1)
					{
						this.cboRngStart.SelectedIndex = num;
						if (this.CurrentParameterField.Validate(this.cboRngStart.SelectedValue, true))
						{
							obj = this.cboRngStart.SelectedItem;
							startText = this.cboRngStart.Text;
						}
					}
				}
				else if (currentParameterField.Validate(this.cboRngStart.SelectedValue, true))
				{
					obj = this.cboRngStart.SelectedItem;
				}
			}
			if (!currentParameterField.IsNoUpperLimit())
			{
				endText = this.cboRngEnd.Text;
				int selectedIndex = this.cboRngEnd.SelectedIndex;
				if (selectedIndex < 0)
				{
					obj2 = currentParameterField.Validate(this.cboRngEnd.Text, true);
					if (obj2 == null)
					{
						this.cboRngEnd.Focus();
						return;
					}
					int num = this.FindDefaultValueIndex(this.cboRngEnd.Items, obj2);
					if (num > -1)
					{
						this.cboRngEnd.SelectedIndex = num;
						if (this.CurrentParameterField.Validate(this.cboRngEnd.SelectedValue, true))
						{
							obj2 = this.cboRngEnd.SelectedItem;
							endText = this.cboRngEnd.Text;
						}
					}
				}
				else if (currentParameterField.Validate(this.cboRngEnd.SelectedValue, true))
				{
					obj2 = this.cboRngEnd.SelectedItem;
				}
			}
			object obj3 = obj;
			object obj4 = obj2;
			if (obj is ParameterFieldValueInfo)
			{
				obj3 = ((ParameterFieldValueInfo)obj).Value;
			}
			if (obj2 is ParameterFieldValueInfo)
			{
				obj4 = ((ParameterFieldValueInfo)obj2).Value;
			}
			if (currentParameterField.ValidateRange(obj3, obj4))
			{
				ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
				parameterRangeValue.StartValue = obj3;
				parameterRangeValue.EndValue = obj4;
				parameterRangeValue.UpperBoundType = currentParameterField.upperBoundType;
				parameterRangeValue.LowerBoundType = currentParameterField.lowerBoundType;
				if (this.AddRangeValue(parameterRangeValue, startText, endText, true))
				{
					currentParameterField.CurrentValues.Add(parameterRangeValue);
					if (obj != null)
					{
						if (obj is ParameterFieldValueInfo)
						{
							this.AdvanceCombo(this.cboRngStart, ((ParameterFieldValueInfo)obj).Text);
						}
						else
						{
							this.AdvanceCombo(this.cboRngStart, currentParameterField.FormatParameterValue(obj));
						}
					}
					if (obj2 != null)
					{
						if (obj2 is ParameterFieldValueInfo)
						{
							this.AdvanceCombo(this.cboRngEnd, ((ParameterFieldValueInfo)obj2).Text);
						}
						else
						{
							this.AdvanceCombo(this.cboRngEnd, currentParameterField.FormatParameterValue(obj2));
						}
					}
				}
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001469C File Offset: 0x0001369C
		private bool AddDiscreteValue(ParameterFieldInfo paramFld, object objDiscrete, bool bNeedCheck)
		{
			if (objDiscrete is ParameterFieldValueInfo)
			{
				ParameterFieldValueInfo parameterFieldValueInfo = (ParameterFieldValueInfo)objDiscrete;
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.Text = parameterFieldValueInfo.Text;
				listViewItem.Tag = parameterFieldValueInfo.Value;
				if (!this.FindExactCurrentValue(this.lstValues, parameterFieldValueInfo.Value))
				{
					int count = this.lstValues.Items.Count;
					ListViewItem listViewItem2 = this.lstValues.Items.Insert(count, listViewItem);
					this.lstValues.SelectedItems.Clear();
					listViewItem2.Selected = true;
					this.lstValues.EnsureVisible(this.lstValues.Items.Count - 1);
					return true;
				}
			}
			else
			{
				if (this.FindExactCurrentValue(this.lstValues, objDiscrete))
				{
					return false;
				}
				if (!this.FindExactCurrentValue(this.lstValues, objDiscrete))
				{
					string text = string.Empty;
					if (bNeedCheck)
					{
						text = paramFld.FormatParameterValue(objDiscrete);
					}
					else if (objDiscrete == null)
					{
						text = string.Empty;
					}
					else
					{
						text = objDiscrete.ToString();
					}
					int count = this.lstValues.Items.Count;
					ListViewItem listViewItem = this.lstValues.Items.Insert(count, text);
					listViewItem.Tag = objDiscrete;
					this.lstValues.SelectedItems.Clear();
					listViewItem.Selected = true;
					this.lstValues.EnsureVisible(this.lstValues.Items.Count - 1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001484C File Offset: 0x0001384C
		private bool AddRangeValue(ParameterRangeValue rngValue, string startText, string endText, bool bNeedCheck)
		{
			bool result;
			if (!this.FindExactCurrentValue(this.lstValues, rngValue))
			{
				ParameterFieldInfo currentParameterField = this.CurrentParameterField;
				bool incValue = currentParameterField.IsIncludeStart();
				bool noLB = currentParameterField.IsNoLowerLimit();
				bool incValue2 = currentParameterField.IsIncludeEnd();
				bool noUB = currentParameterField.IsNoUpperLimit();
				string strItem = startText;
				if (startText.Length == 0)
				{
					if (bNeedCheck)
					{
						strItem = currentParameterField.FormatParameterValue(rngValue.StartValue);
					}
					else if (rngValue.StartValue == null)
					{
						strItem = string.Empty;
					}
					else
					{
						strItem = rngValue.StartValue.ToString();
					}
				}
				string strItem2 = endText;
				if (endText.Length == 0)
				{
					if (bNeedCheck)
					{
						strItem2 = currentParameterField.FormatParameterValue(rngValue.EndValue);
					}
					else if (rngValue.EndValue == null)
					{
						strItem2 = string.Empty;
					}
					else
					{
						strItem2 = rngValue.EndValue.ToString();
					}
				}
				string text = this.MakeStartItem(strItem, incValue, noLB);
				string text2 = this.MakeEndItem(strItem2, incValue2, noUB);
				int count = this.lstValues.Items.Count;
				ListViewItem listViewItem = this.lstValues.Items.Insert(count, text);
				listViewItem.Tag = rngValue;
				ListViewItem.ListViewSubItem listViewSubItem = new ListViewItem.ListViewSubItem();
				listViewSubItem.Text = text2;
				listViewItem.SubItems.Add(listViewSubItem);
				this.lstValues.SelectedItems.Clear();
				listViewItem.Selected = true;
				this.lstValues.EnsureVisible(this.lstValues.Items.Count - 1);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000149F8 File Offset: 0x000139F8
		private bool RemoveCurrentValue(ListViewItem lstItem, ParameterFieldInfo paramFld)
		{
			bool result = false;
			string str = lstItem.Text;
			string str2 = string.Empty;
			DiscreteOrRangeKind discreteOrRangeKind = DiscreteOrRangeKind.DiscreteValue;
			if (lstItem.SubItems.Count > 1)
			{
				discreteOrRangeKind = DiscreteOrRangeKind.RangeValue;
				str2 = lstItem.SubItems[1].Text;
				str += str2;
			}
			int count = paramFld.CurrentValues.Count;
			for (int i = 0; i < count; i++)
			{
				ParameterValue parameterValue = paramFld.CurrentValues[i];
				DiscreteOrRangeKind kind = parameterValue.Kind;
				if (kind == discreteOrRangeKind)
				{
					if (kind == DiscreteOrRangeKind.DiscreteValue)
					{
						object value = ((ParameterDiscreteValue)parameterValue).Value;
						if (value == lstItem.Tag)
						{
							paramFld.CurrentValues.RemoveAt(i);
							result = true;
							break;
						}
					}
					else
					{
						if (kind != DiscreteOrRangeKind.RangeValue)
						{
							break;
						}
						if (lstItem.Tag is ParameterRangeValue)
						{
							ParameterRangeValue parameterRangeValue = (ParameterRangeValue)lstItem.Tag;
							if (parameterRangeValue.Equals((ParameterRangeValue)parameterValue))
							{
								paramFld.CurrentValues.RemoveAt(i);
								result = true;
								break;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00014B54 File Offset: 0x00013B54
		private bool FindExactCurrentValue(ListView lstView, object val)
		{
			ListView.ListViewItemCollection items = lstView.Items;
			foreach (object obj in items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (object.Equals(listViewItem.Tag, val))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00014BDC File Offset: 0x00013BDC
		private void chkRngStartInclude_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.bEnabling)
			{
				if (this.chkRngStartNoLowerLimit.Checked)
				{
					this.btnRngSelect.Enabled = (this.cboRngEnd.Text != string.Empty);
				}
				else
				{
					this.btnRngSelect.Enabled = (this.cboRngStart.Text != string.Empty && this.cboRngEnd.Text != string.Empty);
					bool @checked = this.chkRngStartInclude.Checked;
					if (@checked)
					{
						this.CurrentParameterField.lowerBoundType = RangeBoundType.BoundInclusive;
					}
					else
					{
						this.CurrentParameterField.lowerBoundType = RangeBoundType.BoundExclusive;
					}
				}
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00014CA4 File Offset: 0x00013CA4
		private void chkRngEndInclude_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.bEnabling)
			{
				if (this.chkRngEndNoUpperLimit.Checked)
				{
					this.btnRngSelect.Enabled = (this.cboRngStart.Text != string.Empty);
				}
				else
				{
					this.btnRngSelect.Enabled = (this.cboRngStart.Text != string.Empty && this.cboRngEnd.Text != string.Empty);
					bool @checked = this.chkRngEndInclude.Checked;
					if (@checked)
					{
						this.CurrentParameterField.upperBoundType = RangeBoundType.BoundInclusive;
					}
					else
					{
						this.CurrentParameterField.upperBoundType = RangeBoundType.BoundExclusive;
					}
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00014D6C File Offset: 0x00013D6C
		private void chkRngStartNoLowerLimit_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.bEnabling)
			{
				bool @checked = this.chkRngStartNoLowerLimit.Checked;
				if (@checked)
				{
					this.CurrentParameterField.lowerBoundType = RangeBoundType.NoBound;
				}
				else if (this.chkRngStartInclude.Checked)
				{
					this.CurrentParameterField.lowerBoundType = RangeBoundType.BoundInclusive;
				}
				else
				{
					this.CurrentParameterField.lowerBoundType = RangeBoundType.BoundExclusive;
				}
				if (this.CurrentParameterField.IsNoLowerLimit())
				{
					this.cboRngStart.Enabled = false;
					this.chkRngStartInclude.Checked = false;
					this.chkRngStartInclude.Enabled = false;
					this.dtpRngStartDate.Enabled = false;
					this.dtpRngStartTime.Enabled = false;
					this.chkRngEndNoUpperLimit.Checked = false;
					this.chkRngEndNoUpperLimit.Enabled = false;
				}
				else
				{
					this.cboRngStart.Enabled = true;
					this.chkRngStartInclude.Checked = true;
					this.chkRngStartInclude.Enabled = true;
					this.chkRngEndNoUpperLimit.Enabled = true;
					this.dtpRngStartDate.Enabled = true;
					this.dtpRngStartTime.Enabled = true;
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00014EA0 File Offset: 0x00013EA0
		private void chkRngEndNoUpperLimit_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.bEnabling)
			{
				bool @checked = this.chkRngEndNoUpperLimit.Checked;
				if (@checked)
				{
					this.CurrentParameterField.upperBoundType = RangeBoundType.NoBound;
				}
				else if (this.chkRngEndInclude.Checked)
				{
					this.CurrentParameterField.upperBoundType = RangeBoundType.BoundInclusive;
				}
				else
				{
					this.CurrentParameterField.upperBoundType = RangeBoundType.BoundExclusive;
				}
				if (this.CurrentParameterField.IsNoUpperLimit())
				{
					this.cboRngEnd.Enabled = false;
					this.chkRngEndInclude.Checked = false;
					this.chkRngEndInclude.Enabled = false;
					this.dtpRngEndDate.Enabled = false;
					this.dtpRngEndTime.Enabled = false;
					this.chkRngStartNoLowerLimit.Checked = false;
					this.chkRngStartNoLowerLimit.Enabled = false;
				}
				else
				{
					this.cboRngEnd.Enabled = true;
					this.chkRngEndInclude.Checked = true;
					this.chkRngEndInclude.Enabled = true;
					this.chkRngStartNoLowerLimit.Enabled = true;
					this.dtpRngEndDate.Enabled = true;
					this.dtpRngEndTime.Enabled = true;
				}
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00014FD8 File Offset: 0x00013FD8
		private void lstValues_SelChanged(object sender, EventArgs e)
		{
			this.EnableControls();
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014FE4 File Offset: 0x00013FE4
		private void btnRemove_Click(object sender, EventArgs e)
		{
			if (this.lstValues.SelectedItems.Count > 0)
			{
				ListViewItem listViewItem = this.lstValues.SelectedItems[0];
				int index = listViewItem.Index;
				if (this.RemoveCurrentValue(listViewItem, this.CurrentParameterField))
				{
					listViewItem.Remove();
					int count = this.lstValues.Items.Count;
					if (count > 0)
					{
						if (index >= count)
						{
							ListViewItem listViewItem2 = this.lstValues.Items[index - 1];
							this.lstValues.SelectedItems.Clear();
							listViewItem2.Selected = true;
						}
						else
						{
							ListViewItem listViewItem2 = this.lstValues.Items[index];
							this.lstValues.SelectedItems.Clear();
							listViewItem2.Selected = true;
						}
						this.lstValues.Focus();
					}
					this.EnableControls();
				}
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000150E4 File Offset: 0x000140E4
		private void dtpDiscreteDate_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboDefaultValues.SelectedIndex = -1;
			this.cboDefaultValues.Text = this.DateTimeString(currentParameterField, this.dtpDiscreteDate.Value, this.dtpDiscreteTime.Value);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00015130 File Offset: 0x00014130
		private void dtpDiscreteTime_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboDefaultValues.SelectedIndex = -1;
			this.cboDefaultValues.Text = this.DateTimeString(currentParameterField, this.dtpDiscreteDate.Value, this.dtpDiscreteTime.Value);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0001517C File Offset: 0x0001417C
		private void dtpRngStartDate_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboRngStart.SelectedIndex = -1;
			this.cboRngStart.Text = this.DateTimeString(currentParameterField, this.dtpRngStartDate.Value, this.dtpRngStartTime.Value);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000151C8 File Offset: 0x000141C8
		private void dtpRngStartTime_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboRngStart.SelectedIndex = -1;
			this.cboRngStart.Text = this.DateTimeString(currentParameterField, this.dtpRngStartDate.Value, this.dtpRngStartTime.Value);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00015214 File Offset: 0x00014214
		private void dtpRngEndDate_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboRngEnd.SelectedIndex = -1;
			this.cboRngEnd.Text = this.DateTimeString(currentParameterField, this.dtpRngEndDate.Value, this.dtpRngEndTime.Value);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00015260 File Offset: 0x00014260
		private void dtpRngEndTime_ValueChanged(object sender, EventArgs e)
		{
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			this.cboRngEnd.SelectedIndex = -1;
			this.cboRngEnd.Text = this.DateTimeString(currentParameterField, this.dtpRngEndDate.Value, this.dtpRngEndTime.Value);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000152AB File Offset: 0x000142AB
		private void chkPickFromDefaults_Click(object sender, EventArgs e)
		{
			this.CurrentParameterField.pickFromDefaults = this.chkPickFromDefaults.Checked;
			this.UpdateControls(true);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000152CC File Offset: 0x000142CC
		private void chkSetNullValue_Click(object sender, EventArgs e)
		{
			this.CurrentParameterField.setValueToNull = this.chkSetNullValue.Checked;
			this.cboDefaultValues.Enabled = !this.chkSetNullValue.Checked;
			if (!this.cboDefaultValues.Enabled)
			{
				this.cboDefaultValues.Text = string.Empty;
			}
			this.cboRngStart.Enabled = !this.chkSetNullValue.Checked;
			this.chkRngStartNoLowerLimit.Enabled = !this.chkSetNullValue.Checked;
			this.chkRngStartInclude.Enabled = !this.chkSetNullValue.Checked;
			this.cboRngEnd.Enabled = !this.chkSetNullValue.Checked;
			this.chkRngEndNoUpperLimit.Enabled = !this.chkSetNullValue.Checked;
			this.chkRngEndInclude.Enabled = !this.chkSetNullValue.Checked;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000153C8 File Offset: 0x000143C8
		private bool UpdateControls(bool bNeedCheck)
		{
			bool result;
			if (this.m_paramInfos == null)
			{
				result = false;
			}
			else
			{
				ParameterFieldInfo currentParameterField = this.CurrentParameterField;
				this.SetDialogTitle();
				this.SetDialogSubtitle(currentParameterField);
				this.lblPromptVarName.Text = currentParameterField.ParameterFieldName;
				this.SetPromptText(currentParameterField);
				this.chkRngStartNoLowerLimit.Checked = currentParameterField.storedRngStartNoLowerLimit;
				this.chkRngEndNoUpperLimit.Checked = currentParameterField.storedRngEndNoUpperLimit;
				this.UpdateControlsDiscrete(currentParameterField, bNeedCheck);
				this.UpdateControlsRange(currentParameterField, bNeedCheck);
				this.UpdateControlsMultiple(currentParameterField);
				this.UpdateControlsCurrentValues(currentParameterField, bNeedCheck);
				if (currentParameterField.ShowPickFromDefaults())
				{
					this.chkPickFromDefaults.Visible = true;
					this.chkPickFromDefaults.Checked = currentParameterField.pickFromDefaults;
				}
				else
				{
					this.chkPickFromDefaults.Visible = false;
				}
				if (currentParameterField.ShowSetNullValue())
				{
					this.chkSetNullValue.Visible = true;
					this.chkSetNullValue.Checked = currentParameterField.setValueToNull;
					this.cboDefaultValues.Enabled = !this.chkSetNullValue.Checked;
				}
				else
				{
					this.chkSetNullValue.Checked = false;
					this.chkSetNullValue.Visible = false;
				}
				this.EnableControls();
				result = true;
			}
			return result;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00015518 File Offset: 0x00014518
		private int FindDefaultValueIndex(ComboBox.ObjectCollection list, object targetVal)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is ParameterFieldValueInfo)
				{
					ParameterFieldValueInfo parameterFieldValueInfo = (ParameterFieldValueInfo)list[i];
					object value = parameterFieldValueInfo.Value;
					if (value is IComparable && targetVal is IComparable)
					{
						if (((IComparable)value.ToString()).CompareTo(targetVal.ToString()) == 0)
						{
							return i;
						}
					}
				}
			}
			return -1;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000155B8 File Offset: 0x000145B8
		private void UpdateControlsDiscrete(ParameterFieldInfo paramFld, bool bNeedCheck)
		{
			if (paramFld.UseDateTimePickers())
			{
				this.txtPassword.Visible = false;
				this.UpdateControlsDiscreteDateTime(paramFld);
			}
			else
			{
				bool flag = paramFld.IsKindOfDiscreteValue();
				this.lblDefaultValues.Visible = flag;
				this.dtpDiscreteDate.Visible = (this.dtpDiscreteTime.Visible = false);
				if (flag)
				{
					if (paramFld.IsPassword())
					{
						this.cboDefaultValues.Visible = false;
						this.txtPassword.Visible = true;
					}
					else
					{
						this.txtPassword.Visible = false;
						this.cboDefaultValues.Visible = true;
						this.cboDefaultValues.BeginUpdate();
						this.cboDefaultValues.Items.Clear();
						if (paramFld.EnableAllowEditingDefaultValue)
						{
							this.cboDefaultValues.DropDownStyle = ComboBoxStyle.DropDown;
						}
						else
						{
							this.cboDefaultValues.DropDownStyle = ComboBoxStyle.DropDownList;
						}
						if (paramFld.DefaultValues.Count > 0)
						{
							if (this.cboDefaultValues.DisplayMember.Length == 0)
							{
								this.cboDefaultValues.DisplayMember = "Text";
							}
							if (this.cboDefaultValues.ValueMember.Length == 0)
							{
								this.cboDefaultValues.ValueMember = "Value";
							}
							foreach (object obj in paramFld.DefaultValueDisplayItems)
							{
								ParameterFieldValueInfo item = (ParameterFieldValueInfo)obj;
								this.cboDefaultValues.Items.Add(item);
							}
						}
						this.cboDefaultValues.EndUpdate();
						if (paramFld.storedDefaultValueIdx < 0)
						{
							if (paramFld.DefaultValues.Count > 0 && paramFld.CurrentValues.Count > 0)
							{
								ParameterValue parameterValue = paramFld.CurrentValues[0];
								if (parameterValue.Kind == DiscreteOrRangeKind.DiscreteValue)
								{
									this.cboDefaultValues.SelectedIndex = this.FindDefaultValueIndex(this.cboDefaultValues.Items, ((ParameterDiscreteValue)parameterValue).Value);
								}
							}
							else if (this.cboDefaultValues.Items.Count > 0)
							{
								this.cboDefaultValues.SelectedIndex = 0;
							}
							else
							{
								this.cboDefaultValues.SelectedIndex = paramFld.storedDefaultValueIdx;
							}
						}
						else
						{
							this.cboDefaultValues.SelectedIndex = paramFld.storedDefaultValueIdx;
						}
						if (this.cboDefaultValues.SelectedIndex == -1)
						{
							if (bNeedCheck)
							{
								this.cboDefaultValues.Text = paramFld.FormatParameterValue(paramFld.storedDefaultValueObject);
							}
							else if (paramFld.storedDefaultValueObject == null)
							{
								this.cboDefaultValues.Text = string.Empty;
							}
							else
							{
								this.cboDefaultValues.Text = paramFld.storedDefaultValueObject.ToString();
							}
						}
					}
				}
				else
				{
					this.txtPassword.Visible = false;
					this.cboDefaultValues.Visible = false;
				}
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00015918 File Offset: 0x00014918
		private void UpdateControlsDiscreteDateTime(ParameterFieldInfo paramFld)
		{
			bool flag = paramFld.IsKindOfDiscreteValue();
			this.lblDefaultValues.Visible = flag;
			this.cboDefaultValues.Visible = false;
			if (flag)
			{
				ParameterValueKind parameterValueKind = paramFld.ParameterValueKind;
				if (this.IsDate(parameterValueKind) || this.IsDatetime(parameterValueKind))
				{
					this.FormatDateTimePicker(this.dtpDiscreteDate, this.cboDefaultValues, parameterValueKind, ParameterValueKind.DateParameter);
					this.dtpDiscreteDate.Visible = true;
				}
				else
				{
					this.dtpDiscreteDate.Visible = false;
				}
				if (this.IsTime(parameterValueKind) || this.IsDatetime(parameterValueKind))
				{
					this.FormatDateTimePicker(this.dtpDiscreteTime, this.cboDefaultValues, parameterValueKind, ParameterValueKind.TimeParameter);
					this.dtpDiscreteTime.Visible = true;
				}
				else
				{
					this.dtpDiscreteTime.Visible = false;
				}
				this.cboDefaultValues.SelectedIndex = -1;
				this.dtpDiscreteDate.Text = paramFld.FormatParameterValue(this.dtpDiscreteDate.Value);
				this.dtpDiscreteTime.Text = paramFld.FormatParameterValue(this.dtpDiscreteTime.Value);
				this.cboDefaultValues.Text = this.DateTimeString(paramFld, this.dtpDiscreteDate.Value, this.dtpDiscreteTime.Value);
			}
			else
			{
				this.dtpDiscreteDate.Visible = (this.dtpDiscreteTime.Visible = false);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00015A94 File Offset: 0x00014A94
		private void UpdateControlsRange(ParameterFieldInfo paramFld, bool bNeedCheck)
		{
			if (paramFld.UseDateTimePickers())
			{
				this.UpdateControlsRangeDateTime(paramFld);
			}
			else
			{
				bool flag = paramFld.IsKindOfRangeValue();
				this.chkRngStartNoLowerLimit.Visible = (this.chkRngEndNoUpperLimit.Visible = (this.chkRngEndInclude.Visible = (this.chkRngStartInclude.Visible = (this.lblRanges.Visible = (this.cboRngEnd.Visible = (this.lblAnd.Visible = (this.cboRngStart.Visible = (this.grpDivider1.Visible = flag))))))));
				this.dtpRngStartDate.Visible = (this.dtpRngStartTime.Visible = (this.dtpRngEndDate.Visible = (this.dtpRngEndTime.Visible = false)));
				if (flag)
				{
					this.cboRngStart.BeginUpdate();
					this.cboRngEnd.BeginUpdate();
					this.cboRngStart.DataSource = null;
					this.cboRngEnd.DataSource = null;
					if (paramFld.EnableAllowEditingDefaultValue)
					{
						this.cboRngEnd.DropDownStyle = ComboBoxStyle.DropDown;
						this.cboRngStart.DropDownStyle = ComboBoxStyle.DropDown;
					}
					else
					{
						this.cboRngEnd.DropDownStyle = ComboBoxStyle.DropDownList;
						this.cboRngStart.DropDownStyle = ComboBoxStyle.DropDownList;
					}
					if (paramFld.DefaultValues.Count > 0)
					{
						if (this.cboRngStart.DisplayMember.Length == 0)
						{
							this.cboRngStart.DisplayMember = "Text";
						}
						if (this.cboRngStart.ValueMember.Length == 0)
						{
							this.cboRngStart.ValueMember = "Value";
						}
						this.cboRngStart.DataSource = paramFld.DefaultValueDisplayItems;
						if (this.cboRngEnd.DisplayMember.Length == 0)
						{
							this.cboRngEnd.DisplayMember = "Text";
						}
						if (this.cboRngEnd.ValueMember.Length == 0)
						{
							this.cboRngEnd.ValueMember = "Value";
						}
						this.cboRngEnd.DataSource = paramFld.DefaultValueDisplayItems;
					}
					this.cboRngEnd.EndUpdate();
					this.cboRngStart.EndUpdate();
					if (paramFld.storedRngStartIdx < 0)
					{
						if (paramFld.DefaultValues.Count > 0 && paramFld.CurrentValues.Count > 0)
						{
							ParameterValue parameterValue = paramFld.CurrentValues[0];
							if (parameterValue.Kind == DiscreteOrRangeKind.RangeValue)
							{
								this.cboRngStart.SelectedIndex = this.FindDefaultValueIndex(this.cboRngStart.Items, ((ParameterRangeValue)parameterValue).StartValue);
							}
						}
						else
						{
							this.cboRngStart.SelectedIndex = paramFld.storedRngStartIdx;
						}
					}
					else
					{
						this.cboRngStart.SelectedIndex = paramFld.storedRngStartIdx;
					}
					if (paramFld.storedRngEndIdx < 0)
					{
						if (paramFld.DefaultValues.Count > 0 && paramFld.CurrentValues.Count > 0)
						{
							ParameterValue parameterValue = paramFld.CurrentValues[0];
							if (parameterValue.Kind == DiscreteOrRangeKind.RangeValue)
							{
								this.cboRngEnd.SelectedIndex = this.FindDefaultValueIndex(this.cboRngEnd.Items, ((ParameterRangeValue)parameterValue).EndValue);
							}
						}
						else
						{
							this.cboRngEnd.SelectedIndex = paramFld.storedRngEndIdx;
						}
					}
					else
					{
						this.cboRngEnd.SelectedIndex = paramFld.storedRngEndIdx;
					}
					if (this.cboRngStart.SelectedIndex == -1)
					{
						if (bNeedCheck)
						{
							this.cboRngStart.Text = paramFld.FormatParameterValue(paramFld.storedRngStartValueObject);
						}
						else if (paramFld.storedRngStartValueObject == null)
						{
							this.cboRngStart.Text = string.Empty;
						}
						else
						{
							this.cboRngStart.Text = paramFld.storedRngStartValueObject.ToString();
						}
					}
					if (this.cboRngEnd.SelectedIndex == -1)
					{
						if (bNeedCheck)
						{
							this.cboRngEnd.Text = paramFld.FormatParameterValue(paramFld.storedRngEndValueObject);
						}
						else if (paramFld.storedRngEndValueObject == null)
						{
							this.cboRngEnd.Text = string.Empty;
						}
						else
						{
							this.cboRngEnd.Text = paramFld.storedRngEndValueObject.ToString();
						}
					}
				}
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00015F58 File Offset: 0x00014F58
		private void UpdateControlsRangeDateTime(ParameterFieldInfo paramFld)
		{
			bool flag = paramFld.IsKindOfRangeValue();
			this.chkRngStartNoLowerLimit.Visible = (this.chkRngEndNoUpperLimit.Visible = (this.chkRngEndInclude.Visible = (this.chkRngStartInclude.Visible = (this.lblRanges.Visible = (this.lblAnd.Visible = (this.grpDivider1.Visible = flag))))));
			this.cboRngEnd.Visible = (this.cboRngStart.Visible = false);
			if (flag)
			{
				ParameterValueKind parameterValueKind = paramFld.ParameterValueKind;
				if (this.IsDate(parameterValueKind) || this.IsDatetime(parameterValueKind))
				{
					this.FormatDateTimePicker(this.dtpRngStartDate, this.cboRngStart, parameterValueKind, ParameterValueKind.DateParameter);
					this.FormatDateTimePicker(this.dtpRngEndDate, this.cboRngEnd, parameterValueKind, ParameterValueKind.DateParameter);
					this.dtpRngStartDate.Visible = (this.dtpRngEndDate.Visible = true);
				}
				else
				{
					this.dtpRngStartDate.Visible = (this.dtpRngEndDate.Visible = false);
				}
				if (this.IsTime(parameterValueKind) || this.IsDatetime(parameterValueKind))
				{
					this.FormatDateTimePicker(this.dtpRngStartTime, this.cboRngStart, parameterValueKind, ParameterValueKind.TimeParameter);
					this.FormatDateTimePicker(this.dtpRngEndTime, this.cboRngEnd, parameterValueKind, ParameterValueKind.TimeParameter);
					this.dtpRngStartTime.Visible = (this.dtpRngEndTime.Visible = true);
				}
				else
				{
					this.dtpRngStartTime.Visible = (this.dtpRngEndTime.Visible = false);
				}
				this.cboRngStart.SelectedIndex = (this.cboRngEnd.SelectedIndex = -1);
				this.dtpRngStartDate.Text = paramFld.FormatParameterValue(this.dtpRngStartDate.Value);
				this.dtpRngStartTime.Text = paramFld.FormatParameterValue(this.dtpRngStartTime.Value);
				this.dtpRngEndDate.Text = paramFld.FormatParameterValue(this.dtpRngEndDate.Value);
				this.dtpRngEndTime.Text = paramFld.FormatParameterValue(this.dtpRngEndTime.Value);
				this.cboRngStart.Text = this.DateTimeString(paramFld, this.dtpRngStartDate.Value, this.dtpRngStartTime.Value);
				this.cboRngEnd.Text = this.DateTimeString(paramFld, this.dtpRngEndDate.Value, this.dtpRngEndTime.Value);
			}
			else
			{
				this.dtpRngStartDate.Visible = (this.dtpRngStartTime.Visible = (this.dtpRngEndDate.Visible = (this.dtpRngEndTime.Visible = false)));
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00016240 File Offset: 0x00015240
		private void UpdateControlsMultiple(ParameterFieldInfo paramFld)
		{
			bool enableAllowMultipleValue = paramFld.EnableAllowMultipleValue;
			this.btnDefaultValues.Visible = (enableAllowMultipleValue && paramFld.IsKindOfDiscreteValue());
			this.btnRngSelect.Visible = (enableAllowMultipleValue && paramFld.IsKindOfRangeValue());
			this.grpDivider2.Visible = (this.lstValues.Visible = (this.btnRemove.Visible = (this.lblValues.Visible = enableAllowMultipleValue)));
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000162C0 File Offset: 0x000152C0
		private void UpdateControlsCurrentValues(ParameterFieldInfo paramFld, bool bNeedCheck)
		{
			this.lstValues.BeginUpdate();
			this.lstValues.Items.Clear();
			for (int i = 0; i < paramFld.CurrentValues.Count; i++)
			{
				ParameterValue parameterValue = paramFld.CurrentValues[i];
				if (parameterValue.Kind == DiscreteOrRangeKind.RangeValue)
				{
					this.AddRangeValue((ParameterRangeValue)parameterValue, string.Empty, string.Empty, bNeedCheck);
				}
				else
				{
					object objDiscrete = this.FindFromDefaultValuesComboBox(((ParameterDiscreteValue)parameterValue).Value);
					this.AddDiscreteValue(paramFld, objDiscrete, bNeedCheck);
				}
			}
			this.lstValues.EndUpdate();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0001636C File Offset: 0x0001536C
		private object FindFromDefaultValuesComboBox(object val)
		{
			ComboBox.ObjectCollection items = this.cboDefaultValues.Items;
			foreach (object obj in items)
			{
				ParameterFieldValueInfo parameterFieldValueInfo = (ParameterFieldValueInfo)obj;
				if (parameterFieldValueInfo.Value == val)
				{
					return parameterFieldValueInfo;
				}
			}
			return val;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000163FC File Offset: 0x000153FC
		private void EnableControls()
		{
			this.btnBack.Enabled = !this.IsFirstItem(this.m_currentIndex);
			if (this.IsLastItem(this.m_currentIndex))
			{
				this.btnNextorFinish.Text = CRViewerSys.GetString("IDS_FINISH");
			}
			else
			{
				this.btnNextorFinish.Text = CRViewerSys.GetString("IDS_NEXT");
			}
			ParameterFieldInfo currentParameterField = this.CurrentParameterField;
			if (currentParameterField.IsDateOrTimeOrDatetime())
			{
				this.btnDefaultValues.Enabled = true;
				this.btnRngSelect.Enabled = true;
			}
			else
			{
				if (currentParameterField.ParameterValueKind == ParameterValueKind.StringParameter)
				{
					this.btnDefaultValues.Enabled = true;
				}
				else
				{
					this.btnDefaultValues.Enabled = !(this.cboDefaultValues.Text == string.Empty);
				}
				if (currentParameterField.IsNoUpperLimit())
				{
					this.btnRngSelect.Enabled = (this.cboRngStart.Text != string.Empty);
				}
				else if (currentParameterField.IsNoLowerLimit())
				{
					this.btnRngSelect.Enabled = (this.cboRngEnd.Text != string.Empty);
				}
				else
				{
					this.btnRngSelect.Enabled = (this.cboRngStart.Text != string.Empty && this.cboRngEnd.Text != string.Empty);
				}
			}
			this.btnRemove.Enabled = (this.lstValues.SelectedItems.Count > 0);
			this.bEnabling = true;
			this.chkRngStartInclude.Checked = currentParameterField.IsIncludeStart();
			this.chkRngEndInclude.Checked = currentParameterField.IsIncludeEnd();
			this.chkRngStartNoLowerLimit.Checked = currentParameterField.IsNoLowerLimit();
			this.chkRngEndNoUpperLimit.Checked = currentParameterField.IsNoUpperLimit();
			if (currentParameterField.ShowSetNullValue())
			{
				this.chkSetNullValue.Checked = currentParameterField.setValueToNull;
			}
			this.bEnabling = false;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00016614 File Offset: 0x00015614
		private bool UpdateUserData()
		{
			bool result;
			if (this.m_savedParamInfos == null)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < this.m_promptParamsToSavedParams.Count; i++)
				{
					ParameterFieldInfo parameterFieldInfo = this.m_paramInfos[i];
					int index = (int)this.m_promptParamsToSavedParams[i];
					ParameterField parameterField = this.m_savedParamInfos[index];
					parameterField.CurrentValues = (ParameterValues)parameterFieldInfo.CurrentValues.Clone();
				}
				result = true;
			}
			return result;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000323 RID: 803 RVA: 0x000166A8 File Offset: 0x000156A8
		private ParameterFieldInfo CurrentParameterField
		{
			get
			{
				return this.m_paramInfos[this.m_currentIndex];
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000166CC File Offset: 0x000156CC
		private bool UpdateData(bool bNeedCheck)
		{
			ParameterFieldInfo parameterFieldInfo = this.m_paramInfos[this.m_currentIndex];
			DiscreteOrRangeKind discreteOrRangeKind = parameterFieldInfo.DiscreteOrRangeKind;
			bool @checked = this.chkRngStartNoLowerLimit.Checked;
			parameterFieldInfo.storedRngStartNoLowerLimit = @checked;
			if (@checked)
			{
				parameterFieldInfo.lowerBoundType = RangeBoundType.NoBound;
			}
			else if (this.chkRngStartInclude.Checked)
			{
				parameterFieldInfo.lowerBoundType = RangeBoundType.BoundInclusive;
			}
			else
			{
				parameterFieldInfo.lowerBoundType = RangeBoundType.BoundExclusive;
			}
			bool checked2 = this.chkRngEndNoUpperLimit.Checked;
			parameterFieldInfo.storedRngEndNoUpperLimit = checked2;
			if (checked2)
			{
				parameterFieldInfo.upperBoundType = RangeBoundType.NoBound;
			}
			else if (this.chkRngEndInclude.Checked)
			{
				parameterFieldInfo.upperBoundType = RangeBoundType.BoundInclusive;
			}
			else
			{
				parameterFieldInfo.upperBoundType = RangeBoundType.BoundExclusive;
			}
			if (parameterFieldInfo.EnableAllowMultipleValue)
			{
				string text = this.cboDefaultValues.Text;
				if (text != string.Empty)
				{
					if (parameterFieldInfo.IsKindOfDiscreteValue())
					{
						object obj;
						if (this.cboDefaultValues.SelectedIndex == -1)
						{
							if (bNeedCheck)
							{
								obj = parameterFieldInfo.Validate(text, false);
								if (obj == null)
								{
									this.cboDefaultValues.Focus();
									return false;
								}
							}
							else
							{
								obj = text;
							}
						}
						else
						{
							obj = this.cboDefaultValues.SelectedItem;
						}
						parameterFieldInfo.storedDefaultValueObject = obj;
						parameterFieldInfo.storedDefaultValueIdx = this.cboDefaultValues.SelectedIndex;
					}
				}
				else
				{
					parameterFieldInfo.storedDefaultValueObject = null;
				}
				if (!parameterFieldInfo.IsNoLowerLimit())
				{
					text = this.cboRngStart.Text;
					if (text != string.Empty)
					{
						object obj2 = null;
						if (parameterFieldInfo.IsKindOfRangeValue())
						{
							if (this.cboRngStart.SelectedIndex == -1)
							{
								if (bNeedCheck)
								{
									if (parameterFieldInfo.Validate(text, false) == null)
									{
										this.cboRngStart.Focus();
										return false;
									}
								}
								else
								{
									obj2 = text;
								}
							}
							else
							{
								obj2 = this.cboRngStart.SelectedItem;
							}
							parameterFieldInfo.storedRngStartValueObject = obj2;
							parameterFieldInfo.storedRngStartIdx = this.cboRngStart.SelectedIndex;
						}
					}
					else
					{
						parameterFieldInfo.storedRngStartValueObject = null;
					}
				}
				if (!parameterFieldInfo.IsNoUpperLimit())
				{
					text = this.cboRngEnd.Text;
					if (text != string.Empty)
					{
						object obj3 = null;
						if (parameterFieldInfo.IsKindOfRangeValue())
						{
							if (this.cboRngEnd.SelectedIndex == -1)
							{
								if (bNeedCheck)
								{
									if (parameterFieldInfo.Validate(text, false) == null)
									{
										this.cboRngEnd.Focus();
										return false;
									}
								}
								else
								{
									obj3 = text;
								}
							}
							else
							{
								obj3 = this.cboRngEnd.SelectedItem;
							}
							parameterFieldInfo.storedRngEndValueObject = obj3;
							parameterFieldInfo.storedRngEndIdx = this.cboRngEnd.SelectedIndex;
						}
					}
					else
					{
						parameterFieldInfo.storedRngEndValueObject = null;
					}
				}
				if (parameterFieldInfo.CurrentValues.Count == 0 && bNeedCheck)
				{
					MessageBox.Show(string.Format(CRViewerSys.GetString("IDS_ERROR_PARAMETER_TYPE"), parameterFieldInfo.LocalizedParameterValueTypeString));
					this.cboDefaultValues.Focus();
					return false;
				}
			}
			else
			{
				string text = this.cboDefaultValues.Text;
				if (discreteOrRangeKind == DiscreteOrRangeKind.DiscreteValue)
				{
					object obj = null;
					if (!this.chkSetNullValue.Checked)
					{
						if (parameterFieldInfo.IsPassword())
						{
							if (bNeedCheck)
							{
								obj = parameterFieldInfo.Validate(this.txtPassword.Text, true);
								if (obj == null)
								{
									this.txtPassword.Focus();
									return false;
								}
							}
							else
							{
								obj = this.txtPassword.Text;
							}
						}
						else if (this.cboDefaultValues.SelectedIndex == -1)
						{
							if (bNeedCheck)
							{
								obj = parameterFieldInfo.Validate(text, true);
								if (obj == null)
								{
									this.cboDefaultValues.Focus();
									return false;
								}
							}
							else
							{
								obj = text;
							}
						}
						else
						{
							obj = this.cboDefaultValues.SelectedItem;
							if (bNeedCheck)
							{
								if (!parameterFieldInfo.Validate(((ParameterFieldValueInfo)obj).Value, true))
								{
									this.cboDefaultValues.Focus();
									return false;
								}
							}
						}
					}
					parameterFieldInfo.storedDefaultValueObject = obj;
					parameterFieldInfo.storedSetToNullFlag = this.chkSetNullValue.Checked;
				}
				else if (discreteOrRangeKind == DiscreteOrRangeKind.RangeValue)
				{
					object obj2 = null;
					object obj3 = null;
					if (!this.chkSetNullValue.Checked)
					{
						if (!parameterFieldInfo.IsNoLowerLimit())
						{
							if (this.cboRngStart.SelectedIndex == -1)
							{
								if (bNeedCheck)
								{
									obj2 = parameterFieldInfo.Validate(this.cboRngStart.Text, true);
									if (obj2 == null)
									{
										this.cboRngStart.Focus();
										return false;
									}
								}
								else
								{
									obj2 = this.cboRngStart.Text;
								}
							}
							else
							{
								obj2 = this.cboRngStart.SelectedItem;
								if (bNeedCheck)
								{
									if (!parameterFieldInfo.Validate(((ParameterFieldValueInfo)obj2).Value, true))
									{
										this.cboRngStart.Focus();
										return false;
									}
								}
							}
						}
						if (discreteOrRangeKind == DiscreteOrRangeKind.RangeValue)
						{
							if (!parameterFieldInfo.IsNoUpperLimit())
							{
								if (this.cboRngEnd.SelectedIndex == -1)
								{
									if (bNeedCheck)
									{
										obj3 = parameterFieldInfo.Validate(this.cboRngEnd.Text, true);
										if (obj3 == null)
										{
											this.cboRngEnd.Focus();
											return false;
										}
									}
									else
									{
										obj3 = this.cboRngEnd.Text;
									}
								}
								else
								{
									obj3 = this.cboRngEnd.SelectedItem;
									if (bNeedCheck)
									{
										if (!parameterFieldInfo.Validate(((ParameterFieldValueInfo)obj3).Value, true))
										{
											this.cboRngEnd.Focus();
											return false;
										}
									}
								}
							}
						}
						object obj4 = obj2;
						object obj5 = obj3;
						if (obj4 is ParameterFieldValueInfo)
						{
							obj4 = ((ParameterFieldValueInfo)obj4).Value;
						}
						if (obj5 is ParameterFieldValueInfo)
						{
							obj5 = ((ParameterFieldValueInfo)obj5).Value;
						}
						if (bNeedCheck && !parameterFieldInfo.ValidateRange(obj4, obj5))
						{
							return false;
						}
					}
					parameterFieldInfo.storedRngStartValueObject = obj2;
					parameterFieldInfo.storedRngEndValueObject = obj3;
				}
				parameterFieldInfo.storedDefaultValueIdx = (parameterFieldInfo.storedRngStartIdx = (parameterFieldInfo.storedRngEndIdx = -1));
				parameterFieldInfo.CurrentValues.Clear();
				if (discreteOrRangeKind == DiscreteOrRangeKind.RangeValue)
				{
					ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
					if (parameterFieldInfo.storedRngStartValueObject is ParameterFieldValueInfo)
					{
						parameterRangeValue.StartValue = ((ParameterFieldValueInfo)parameterFieldInfo.storedRngStartValueObject).Value;
					}
					else
					{
						parameterRangeValue.StartValue = parameterFieldInfo.storedRngStartValueObject;
					}
					if (parameterFieldInfo.storedRngEndValueObject is ParameterFieldValueInfo)
					{
						parameterRangeValue.EndValue = ((ParameterFieldValueInfo)parameterFieldInfo.storedRngEndValueObject).Value;
					}
					else
					{
						parameterRangeValue.EndValue = parameterFieldInfo.storedRngEndValueObject;
					}
					parameterRangeValue.LowerBoundType = parameterFieldInfo.lowerBoundType;
					parameterRangeValue.UpperBoundType = parameterFieldInfo.upperBoundType;
					parameterFieldInfo.CurrentValues.Add(parameterRangeValue);
				}
				else if (discreteOrRangeKind == DiscreteOrRangeKind.DiscreteValue)
				{
					ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
					if (parameterFieldInfo.storedDefaultValueObject is ParameterFieldValueInfo)
					{
						parameterDiscreteValue.Value = ((ParameterFieldValueInfo)parameterFieldInfo.storedDefaultValueObject).Value;
					}
					else
					{
						parameterDiscreteValue.Value = parameterFieldInfo.storedDefaultValueObject;
					}
					parameterFieldInfo.CurrentValues.Add(parameterDiscreteValue);
				}
			}
			return true;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00016F7C File Offset: 0x00015F7C
		private void AdvanceCombo(ComboBox cbo, string str)
		{
			try
			{
				if (cbo.FindStringExact(str) >= 0)
				{
					int selectedIndex = cbo.SelectedIndex;
					if (selectedIndex < cbo.Items.Count - 1)
					{
						cbo.SelectedIndex = selectedIndex + 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00016FE0 File Offset: 0x00015FE0
		private bool IsDate(ParameterValueKind valueType)
		{
			return valueType == ParameterValueKind.DateParameter;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00016FF8 File Offset: 0x00015FF8
		private bool IsTime(ParameterValueKind valueType)
		{
			return valueType == ParameterValueKind.TimeParameter;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00017010 File Offset: 0x00016010
		private bool IsDatetime(ParameterValueKind valueType)
		{
			return valueType == ParameterValueKind.DateTimeParameter;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00017028 File Offset: 0x00016028
		private bool IsLastItem(int index)
		{
			return index >= this.m_paramInfos.Count - 1;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00017050 File Offset: 0x00016050
		private bool IsFirstItem(int index)
		{
			return index == 0;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00017068 File Offset: 0x00016068
		private string MakeStartItem(string strItem, bool incValue, bool noLB)
		{
			string result;
			if (strItem == null)
			{
				result = "(";
			}
			else
			{
				string text;
				if (incValue)
				{
					text = "[";
					if (!noLB)
					{
						text += strItem;
					}
				}
				else
				{
					text = "(";
					if (!noLB)
					{
						text += strItem;
					}
				}
				result = text;
			}
			return result;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000170C4 File Offset: 0x000160C4
		private string MakeEndItem(string strItem, bool incValue, bool noUB)
		{
			string result;
			if (strItem == null)
			{
				result = ")";
			}
			else
			{
				string text;
				if (incValue)
				{
					if (!noUB)
					{
						text = strItem;
					}
					else
					{
						text = string.Empty;
					}
					text += "]";
				}
				else
				{
					if (!noUB)
					{
						text = strItem;
					}
					else
					{
						text = string.Empty;
					}
					text += ")";
				}
				result = text;
			}
			return result;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00017130 File Offset: 0x00016130
		private string DateTimeString(ParameterFieldInfo paramField, DateTime date, DateTime time)
		{
			DateTime dateTime = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, time.Second);
			return paramField.FormatParameterValue(dateTime);
		}

		// Token: 0x040001F1 RID: 497
		public const int IDCANCEL = -1;

		// Token: 0x040001F2 RID: 498
		public const int IDOK = 1;

		// Token: 0x04000217 RID: 535
		private int m_exitCode = -1;

		// Token: 0x04000218 RID: 536
		private ParameterFieldsInfos m_paramInfos = null;

		// Token: 0x04000219 RID: 537
		private int m_currentIndex = 0;

		// Token: 0x0400021A RID: 538
		private bool bEnabling = false;

		// Token: 0x0400021B RID: 539
		private ParameterFields m_savedParamInfos = null;

		// Token: 0x0400021C RID: 540
		private ArrayList m_promptParamsToSavedParams = new ArrayList();
	}
}
