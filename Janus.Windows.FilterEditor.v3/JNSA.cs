using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000003 RID: 3
	[ToolboxItem(false)]
	internal class JNSA : UserControl
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020B8 File Offset: 0x000002B8
		public JNSA(FilterEditor filterEditor, IJanusCondition condition, TypeCode typeCode, EditFilterValue editFilterValue)
		{
			this.a = filterEditor;
			this.a = condition;
			this.a = editFilterValue;
			if (editFilterValue == EditFilterValue.Value1)
			{
				this.a = condition.Value1;
				this.a = condition.ValueField1;
			}
			else
			{
				this.a = condition.Value2;
				this.a = condition.ValueField2;
			}
			if (this.f() != null)
			{
				if (this.a.ConditionOperator == Janus.Data.ConditionOperator.In || this.a.ConditionOperator == Janus.Data.ConditionOperator.NotIn)
				{
					if (this.f().GetType().IsArray)
					{
						this.a((object[])this.f());
					}
					else
					{
						this.a(new object[]
						{
							this.f()
						});
					}
				}
				else if (this.f().GetType().IsArray)
				{
					if (((object[])this.f()).Length > 0)
					{
						this.a(((object[])this.f())[0]);
					}
					else
					{
						this.a(null);
					}
				}
			}
			this.b(typeCode);
			this.a(typeCode);
			this.a(filterEditor.AllowFilterByFieldValue || this.a != null);
			if (this.a != null)
			{
				this.a.Checked = true;
			}
			base.Margin = new Padding(3, 5, 3, 4);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000220A File Offset: 0x0000040A
		public IJanusCondition a()
		{
			return this.a;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002212 File Offset: 0x00000412
		public void a(IJanusCondition A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000221B File Offset: 0x0000041B
		public IJanusValueItemCollection b()
		{
			return this.a;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002223 File Offset: 0x00000423
		public void a(IJanusValueItemCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000222C File Offset: 0x0000042C
		public bool c()
		{
			return this.a;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002234 File Offset: 0x00000434
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a)
				{
					this.i();
					return;
				}
				this.k();
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000225B File Offset: 0x0000045B
		public TypeCode d()
		{
			return this.a;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002263 File Offset: 0x00000463
		public void a(TypeCode A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.q();
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000227B File Offset: 0x0000047B
		public Control e()
		{
			return this.a;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002283 File Offset: 0x00000483
		public void a(Control A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000228C File Offset: 0x0000048C
		public object f()
		{
			return this.a;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002294 File Offset: 0x00000494
		public void a(object A_1)
		{
			if (JNSC.a(this.a, A_1, null, true) != 0)
			{
				this.a = A_1;
				if (this.a == EditFilterValue.Value1)
				{
					this.a.Value1 = A_1;
				}
				else
				{
					this.a.Value2 = A_1;
				}
				this.OnValueChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022E5 File Offset: 0x000004E5
		public IJanusField g()
		{
			return this.a;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000022F0 File Offset: 0x000004F0
		public void a(IJanusField A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == EditFilterValue.Value1)
				{
					this.a.ValueField1 = this.a;
				}
				else
				{
					this.a.ValueField2 = this.a;
				}
				this.OnValueChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002344 File Offset: 0x00000544
		public bool h()
		{
			return this.b;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000234C File Offset: 0x0000054C
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.b)
				{
					this.a(null);
					this.l();
					return;
				}
				this.a(null);
				this.m();
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002384 File Offset: 0x00000584
		private void i()
		{
			this.a = new UICheckBox();
			this.a.VisualStyleManager = this.a.VisualStyleManager;
			this.a.Appearance = System.Windows.Forms.Appearance.Button;
			this.a.ShowFocusRectangle = false;
			this.a.CheckedChanged += this.c;
			this.a.Dock = DockStyle.Right;
			this.a.Width = 18;
			this.a.Image = JNSC.a(ResourceFile2.b());
			this.a.ToolTipText = this.a.BuiltInTextList[BuiltInText.ShowFieldsButtonTooltip];
			if (this.a == null)
			{
				bool enabled = false;
				IJanusTable table = this.a.Field.Table;
				foreach (object obj in table.Fields)
				{
					IJanusField janusField = (IJanusField)obj;
					if (janusField != this.a.Field && janusField.DataTypeCode == this.a.Field.DataTypeCode)
					{
						enabled = true;
						break;
					}
				}
				this.a.Enabled = enabled;
			}
			else
			{
				this.a.Enabled = true;
			}
			base.Controls.Add(this.a);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000024E8 File Offset: 0x000006E8
		private void j()
		{
			this.a = new UIContextMenu();
			this.a.CommandManager = this.a.b();
			IJanusTable table = this.a.Field.Table;
			foreach (object obj in table.Fields)
			{
				IJanusField janusField = (IJanusField)obj;
				if (janusField != this.a.Field && janusField.DataTypeCode == this.a.Field.DataTypeCode && janusField.FilterEditType != Janus.Data.FilterEditType.NoEdit)
				{
					string text = janusField.DisplayName;
					if (text.Length == 0)
					{
						text = janusField.Key;
					}
					UICommand uicommand = new UICommand(janusField.DataMember, text);
					uicommand.Tag = janusField;
					this.a.Commands.Add(uicommand);
				}
			}
			if (this.a != null)
			{
				string text2 = this.a.DisplayName;
				if (text2.Length == 0)
				{
					text2 = this.a.Key;
				}
				if (!this.a.Commands.Contains(this.a.DataMember))
				{
					UICommand uicommand2 = new UICommand(this.a.DataMember, text2);
					uicommand2.Tag = this.a;
					this.a.Commands.Add(uicommand2);
				}
				this.a.Text = text2;
			}
			else
			{
				this.a.Text = this.a.BuiltInTextList[BuiltInText.ChooseFieldText];
			}
			this.a.CommandClick += this.a;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000026A0 File Offset: 0x000008A0
		private void k()
		{
			if (this.a != null)
			{
				this.a.CheckedChanged -= this.c;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026D4 File Offset: 0x000008D4
		private void l()
		{
			if (this.a == null)
			{
				this.a = new UIButton();
				this.a.VisualStyleManager = this.a.VisualStyleManager;
			}
			if (this.a == null)
			{
				this.j();
			}
			if (base.Controls.Contains(this.a))
			{
				base.Controls.Remove(this.a);
			}
			this.a.DropDownContextMenu = this.a;
			this.a.ButtonStyle = Janus.Windows.EditControls.ButtonStyle.DropDown;
			this.a.AutoSize = false;
			this.a.Dock = DockStyle.Fill;
			this.a.Tag = this.g();
			this.a.ShowFocusRectangle = false;
			this.a.WordWrap = false;
			this.a.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.a.Margin = new Padding(0);
			this.a.LostFocus += this.b;
			base.Controls.Add(this.a);
			base.Controls.SetChildIndex(this.a, 0);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000027F4 File Offset: 0x000009F4
		private void m()
		{
			if (this.a != null)
			{
				if (base.Controls.Contains(this.a))
				{
					base.Controls.Remove(this.a);
				}
				if (this.a is ISupportVisualStyles)
				{
					((ISupportVisualStyles)this.a).VisualStyleManager = this.a.VisualStyleManager;
				}
				this.r();
				this.a.Dock = DockStyle.Fill;
				this.a.Margin = new Padding(0);
				this.a.KeyDown += this.a;
				this.a.LostFocus += this.b;
				if (this.a is CalendarCombo)
				{
					((CalendarCombo)this.a).BindableValueChanged += this.a;
				}
				else if (this.a is UIComboBox)
				{
					((UIComboBox)this.a).SelectedValueChanged += this.a;
				}
				else if (this.a is CheckedComboBox)
				{
					((CheckedComboBox)this.a).CheckedValuesChanged += this.a;
				}
				base.Controls.Add(this.a);
				base.Controls.SetChildIndex(this.a, 0);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000294C File Offset: 0x00000B4C
		private void n()
		{
			if (this.a != null)
			{
				this.a.KeyDown -= this.a;
				this.a.LostFocus -= this.b;
				if (this.a is CalendarCombo)
				{
					((CalendarCombo)this.a).BindableValueChanged -= this.a;
				}
				else if (this.a is UIComboBox)
				{
					((UIComboBox)this.a).SelectedValueChanged -= this.a;
				}
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000029F8 File Offset: 0x00000BF8
		private void o()
		{
			if (this.a != null)
			{
				this.a.LostFocus -= this.b;
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.CommandClick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002A68 File Offset: 0x00000C68
		private void p()
		{
			CheckedComboBox checkedComboBox = new CheckedComboBox();
			checkedComboBox.AutoSize = false;
			checkedComboBox.DropDownDataSource = this.b();
			checkedComboBox.DropDownButtonsVisible = false;
			checkedComboBox.DropDownList.ColumnAutoResize = true;
			GridEXColumn gridEXColumn = new GridEXColumn();
			gridEXColumn.ActAsSelector = true;
			gridEXColumn.Width = 22;
			gridEXColumn.AllowSize = false;
			checkedComboBox.DropDownList.Columns.Add(gridEXColumn);
			gridEXColumn = checkedComboBox.DropDownList.Columns.Add(global::a.a("ᒽᓎᓡᓝ"), ColumnType.Text);
			gridEXColumn.Caption = global::a.a("");
			checkedComboBox.DropDownValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			checkedComboBox.DropDownDisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a = checkedComboBox;
			this.m();
			if (this.f() != null)
			{
				checkedComboBox.CheckedValues = (object[])this.f();
				return;
			}
			checkedComboBox.CheckedValues = null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002B48 File Offset: 0x00000D48
		private void q()
		{
			this.n();
			if (this.a.ConditionOperator == Janus.Data.ConditionOperator.NotIn || this.a.ConditionOperator == Janus.Data.ConditionOperator.In)
			{
				this.p();
				return;
			}
			Janus.Data.FilterEditType filterEditType = this.a.Field.FilterEditType;
			if (filterEditType == Janus.Data.FilterEditType.Default)
			{
				filterEditType = this.a.Field.DefaultFilterEditType;
			}
			switch (filterEditType)
			{
			case Janus.Data.FilterEditType.ComboBox:
			case Janus.Data.FilterEditType.DropDownList:
			{
				UIComboBox uicomboBox = new UIComboBox();
				uicomboBox.AutoSize = false;
				this.a = uicomboBox;
				uicomboBox.BindingContext = new BindingContext();
				if (filterEditType == Janus.Data.FilterEditType.DropDownList)
				{
					uicomboBox.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
				}
				if (this.a == TypeCode.Boolean)
				{
					uicomboBox.Items.Add(new UIComboBoxItem(this.a.BuiltInTextList[BuiltInText.True], true));
					uicomboBox.Items.Add(new UIComboBoxItem(this.a.BuiltInTextList[BuiltInText.False], false));
				}
				else
				{
					uicomboBox.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
					uicomboBox.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
					uicomboBox.DataSource = this.b();
				}
				uicomboBox.SelectedValue = this.f();
				this.m();
				return;
			}
			case Janus.Data.FilterEditType.CalendarCombo:
			{
				CalendarCombo calendarCombo = new CalendarCombo();
				calendarCombo.AutoSize = false;
				calendarCombo.TodayButtonText = this.a.BuiltInTextList[BuiltInText.CalendarTodayText];
				if (this.a.Field.FormatString != null && this.a.Field.FormatString.Length > 0)
				{
					calendarCombo.DateFormat = DateFormat.Custom;
					calendarCombo.CustomFormat = this.a.Field.FormatString;
				}
				this.a = calendarCombo;
				this.m();
				return;
			}
			default:
				switch (this.a)
				{
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
					this.a = new NumericEditBox
					{
						ValueType = JNSC.a(this.a),
						NullBehavior = NumericEditNullBehavior.AllowNull,
						AutoSize = false,
						FormatString = this.a.Field.FormatString
					};
					break;
				default:
					this.a = new EditBox
					{
						AutoSize = false
					};
					break;
				}
				this.m();
				return;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002DA0 File Offset: 0x00000FA0
		private void r()
		{
			if (this.b)
			{
				this.a.Tag = this.g();
				return;
			}
			if (this.a is NumericEditBox)
			{
				((NumericEditBox)this.a).Value = this.f();
				return;
			}
			if (this.a is CalendarCombo)
			{
				((CalendarCombo)this.a).BindableValue = this.f();
				return;
			}
			if (this.a is UIComboBox)
			{
				((UIComboBox)this.a).SelectedValue = this.f();
				return;
			}
			if (this.a is CheckedComboBox)
			{
				((CheckedComboBox)this.a).CheckedValues = (object[])this.f();
				return;
			}
			if (this.f() != null)
			{
				this.a.Text = this.f().ToString();
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002E90 File Offset: 0x00001090
		private void c(bool A_1)
		{
			if (A_1)
			{
				this.r();
				return;
			}
			if (this.b)
			{
				this.a(this.a.Tag as IJanusField);
				return;
			}
			if (this.a is NumericEditBox)
			{
				this.a(((NumericEditBox)this.a).Value);
				return;
			}
			if (this.a is CalendarCombo)
			{
				this.a(((CalendarCombo)this.a).BindableValue);
				return;
			}
			if (this.a is UIComboBox)
			{
				this.a(((UIComboBox)this.a).SelectedValue);
				return;
			}
			if (this.a is CheckedComboBox)
			{
				this.a(((CheckedComboBox)this.a).CheckedValues);
				return;
			}
			this.a(this.a.Text);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F67 File Offset: 0x00001167
		private void a(object A_1, CommandEventArgs A_2)
		{
			this.a.Tag = A_2.Command.Tag;
			this.a.Text = A_2.Command.Text;
			this.c(false);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002F9C File Offset: 0x0000119C
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyData == Keys.Return)
			{
				this.c(false);
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					Form form = this.e().FindForm();
					if (form != null)
					{
						form.ActiveControl = null;
					}
					return;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			if (A_2.KeyData == Keys.Escape)
			{
				this.c(true);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003008 File Offset: 0x00001208
		private void a(object A_1, EventArgs A_2)
		{
			this.c(false);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003011 File Offset: 0x00001211
		private void b(object A_1, EventArgs A_2)
		{
			this.c(false);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000301C File Offset: 0x0000121C
		private void b(TypeCode A_1)
		{
			Janus.Data.FilterEditType filterEditType = this.a.Field.FilterEditType;
			if (filterEditType == Janus.Data.FilterEditType.Default)
			{
				filterEditType = this.a.Field.DefaultFilterEditType;
			}
			if (filterEditType == Janus.Data.FilterEditType.ComboBox || filterEditType == Janus.Data.FilterEditType.DropDownList || this.a.ConditionOperator == Janus.Data.ConditionOperator.NotIn || this.a.ConditionOperator == Janus.Data.ConditionOperator.In)
			{
				FetchFieldValuesEventArgs fetchFieldValuesEventArgs = this.a.a(this.a);
				if (fetchFieldValuesEventArgs.HasValueList != Janus.Windows.FilterEditor.TriState.False)
				{
					this.a(fetchFieldValuesEventArgs.ValueList);
					if (this.b() == null)
					{
						this.a(this.a.Field.GetFilterValueList());
					}
				}
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000030B9 File Offset: 0x000012B9
		private void c(object A_1, EventArgs A_2)
		{
			this.b(this.a.Checked);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000030CC File Offset: 0x000012CC
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000030E5 File Offset: 0x000012E5
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000030FE File Offset: 0x000012FE
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003115 File Offset: 0x00001315
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.n();
			this.o();
			this.k();
			base.Dispose(disposing);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003146 File Offset: 0x00001346
		private void s()
		{
			base.SuspendLayout();
			base.Name = global::a.a("ᒮᓍᓒᓝᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x04000002 RID: 2
		private UIButton a;

		// Token: 0x04000003 RID: 3
		private UICheckBox a;

		// Token: 0x04000004 RID: 4
		private FilterEditor a;

		// Token: 0x04000005 RID: 5
		private EditFilterValue a;

		// Token: 0x04000006 RID: 6
		private UIContextMenu a;

		// Token: 0x04000007 RID: 7
		private IJanusCondition a;

		// Token: 0x04000008 RID: 8
		private IJanusValueItemCollection a;

		// Token: 0x04000009 RID: 9
		private bool a;

		// Token: 0x0400000A RID: 10
		private TypeCode a;

		// Token: 0x0400000B RID: 11
		private Control a;

		// Token: 0x0400000C RID: 12
		private object a;

		// Token: 0x0400000D RID: 13
		private IJanusField a;

		// Token: 0x0400000E RID: 14
		private bool b;

		// Token: 0x0400000F RID: 15
		private EventHandler a;

		// Token: 0x04000010 RID: 16
		private IContainer a;
	}
}
