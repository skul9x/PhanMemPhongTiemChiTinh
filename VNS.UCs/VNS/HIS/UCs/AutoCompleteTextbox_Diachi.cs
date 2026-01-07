using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000029 RID: 41
	public class AutoCompleteTextbox_Diachi : TextBox
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600027A RID: 634 RVA: 0x0000EB78 File Offset: 0x0000CD78
		// (remove) Token: 0x0600027B RID: 635 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		public event AutoCompleteTextbox_Diachi.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000EC07 File Offset: 0x0000CE07
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000EC10 File Offset: 0x0000CE10
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000EC27 File Offset: 0x0000CE27
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000EC30 File Offset: 0x0000CE30
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000EC47 File Offset: 0x0000CE47
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000EC50 File Offset: 0x0000CE50
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000EC67 File Offset: 0x0000CE67
		public TextBox txtMyID { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000EC70 File Offset: 0x0000CE70
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000EC87 File Offset: 0x0000CE87
		public TextBox txtMyCode { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000EC90 File Offset: 0x0000CE90
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000ECA7 File Offset: 0x0000CEA7
		public TextBox txtMyName { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000ECC7 File Offset: 0x0000CEC7
		public Control txtNext { get; set; }

		// Token: 0x0600028A RID: 650 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		public AutoCompleteTextbox_Diachi()
		{
			this.MinTypedCharacters = 2;
			this.MaxHeight = -1;
			this.RaiseEvent = false;
			this.ExtraWidth = 0;
			this.splitChar = '@';
			this.splitCharIDAndCode = '#';
			this.FillValueAfterSelect = false;
			this.CaseSensitive = false;
			this.AutoCompleteList = new List<string>();
			this.listBox = new ListBox();
			this.listBox.Name = "SuggestionListBox";
			this.listBox.Font = this.Font;
			this.listBox.Visible = true;
			this.listBox.BackColor = Color.FromArgb(192, 255, 255);
			this.listBox.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.listBox.ScrollAlwaysVisible = true;
			this.panel = new Panel();
			this.panel.Visible = false;
			this.panel.Font = this.Font;
			this.panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.panel.ClientSize = new Size(1, 1);
			this.panel.Name = "SuggestionPanel";
			this.panel.Padding = new Padding(0, 0, 0, 0);
			this.panel.Margin = new Padding(0, 0, 0, 0);
			this.panel.BackColor = Color.Transparent;
			this.panel.ForeColor = Color.Transparent;
			this.panel.Text = "";
			this.panel.PerformLayout();
			if (!this.panel.Controls.Contains(this.listBox))
			{
				this.panel.Controls.Add(this.listBox);
			}
			this.listBox.Dock = DockStyle.Fill;
			this.listBox.SelectionMode = SelectionMode.One;
			this.listBox.KeyDown += this.listBox_KeyDown;
			this.listBox.MouseClick += this.listBox_MouseClick;
			this.listBox.MouseDoubleClick += this.listBox_MouseDoubleClick;
			this.listBox.SelectedIndexChanged += this.listBox_SelectedIndexChanged;
			this.CurrentAutoCompleteList = new List<string>();
			this.CurrentAutoCompleteList_IDAndCode = new List<string>();
			this.listBox.DataSource = this.CurrentAutoCompleteList;
			this.oldText = this.Text;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000EF84 File Offset: 0x0000D184
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000EFA1 File Offset: 0x0000D1A1
		public Color _backcolor
		{
			get
			{
				return this.listBox.BackColor;
			}
			set
			{
				this.listBox.BackColor = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000EFB4 File Offset: 0x0000D1B4
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000EFD1 File Offset: 0x0000D1D1
		public Font _Font
		{
			get
			{
				return this.listBox.Font;
			}
			set
			{
				this.listBox.Font = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000EFFB File Offset: 0x0000D1FB
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000F004 File Offset: 0x0000D204
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000F01B File Offset: 0x0000D21B
		public int ExtraWidth { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000F024 File Offset: 0x0000D224
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000F03B File Offset: 0x0000D23B
		public bool CaseSensitive { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000F050 File Offset: 0x0000D250
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000F044 File Offset: 0x0000D244
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x170000B5 RID: 181
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000F067 File Offset: 0x0000D267
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000F080 File Offset: 0x0000D280
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000F097 File Offset: 0x0000D297
		public int MinTypedCharacters { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000F0B7 File Offset: 0x0000D2B7
		public char splitChar { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000F0D7 File Offset: 0x0000D2D7
		public char splitCharIDAndCode { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000F0E0 File Offset: 0x0000D2E0
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000F100 File Offset: 0x0000D300
		public int SelectedIndex
		{
			get
			{
				return this.listBox.SelectedIndex;
			}
			set
			{
				if (this.listBox.Items.Count != 0)
				{
					this.listBox.SelectedIndex = value;
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000F134 File Offset: 0x0000D334
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000F14B File Offset: 0x0000D34B
		public string Drug_ID { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000F160 File Offset: 0x0000D360
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000F154 File Offset: 0x0000D354
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000F180 File Offset: 0x0000D380
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000F177 File Offset: 0x0000D377
		public bool RaiseEvent { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000F1A0 File Offset: 0x0000D3A0
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000F197 File Offset: 0x0000D397
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000F1B7 File Offset: 0x0000D3B7
		public int MaxHeight { get; set; }

		// Token: 0x060002AA RID: 682 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
		public void HideSuggestionListBox()
		{
			if (base.TopLevelControl != null)
			{
				this.panel.Hide();
				if (base.TopLevelControl.Controls.Contains(this.panel))
				{
					base.TopLevelControl.Controls.Remove(this.panel);
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000F238 File Offset: 0x0000D438
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if (args.KeyCode == Keys.Up || args.KeyCode == Keys.NumPad8)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Down || args.KeyCode == Keys.NumPad2)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Prior)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Next)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Return)
			{
				this.AllowChangedListBox = false;
				if (this.listBox.SelectedIndex != -1 && this.CurrentAutoCompleteList.Count > 0)
				{
					this.SelectItem();
				}
				this.listBox.SelectedIndex = -1;
				this.AllowChangedListBox = true;
				if (this.txtNext != null)
				{
					this.txtNext.Focus();
				}
				args.Handled = true;
			}
			else
			{
				base.OnKeyDown(args);
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F3A8 File Offset: 0x0000D5A8
		protected override void OnLostFocus(EventArgs e)
		{
			try
			{
				if (!this.panel.ContainsFocus)
				{
					base.OnLostFocus(e);
					this.HideSuggestionListBox();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000F404 File Offset: 0x0000D604
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000F438 File Offset: 0x0000D638
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000F478 File Offset: 0x0000D678
		private void listBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowChangedListBox && base.TopLevelControl.Controls.Contains(this.panel))
				{
					if (this.RaiseEvent)
					{
						this._OnSelectionChanged();
					}
					if (this.AllowChangedListBox && (this.CurrentAutoCompleteList.Count <= 0 || this.listBox.SelectedItem == null))
					{
						this.txtMyID.Text = "";
						this.txtMyID_Edit.Text = "";
						this.txtMyCode.Text = "";
						this.txtMyCode_Edit.Text = "";
						this.txtMyName.Clear();
						this.txtMyName_Edit.Clear();
					}
					else if (this.CurrentAutoCompleteList.Count == this.CurrentAutoCompleteList_IDAndCode.Count)
					{
						string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
						{
							this.splitCharIDAndCode
						});
						if (array.Length == 2)
						{
							if (this.txtMyID != null)
							{
								this.txtMyID.Text = array[0];
							}
							if (this.txtMyID_Edit != null)
							{
								this.txtMyID_Edit.Text = array[0];
							}
							if (this.txtMyCode != null)
							{
								this.txtMyCode.Text = array[1];
							}
							if (this.txtMyCode_Edit != null)
							{
								this.txtMyCode_Edit.Text = array[1];
							}
							if (this.txtMyName != null)
							{
								this.txtMyName.Text = this.listBox.SelectedItem.ToString();
							}
							if (this.txtMyName_Edit != null)
							{
								this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
							}
						}
						if (this.RaiseEvent)
						{
							this._OnSelectionChanged();
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000F6C8 File Offset: 0x0000D8C8
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000F6D2 File Offset: 0x0000D8D2
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000F6DC File Offset: 0x0000D8DC
		private void MoveSelectionInListBox(int Index)
		{
			if (Index <= -1)
			{
				this.SelectedIndex = this.listBox.Items.Count - 1;
			}
			else if (Index > this.listBox.Items.Count - 1)
			{
				this.SelectedIndex = 0;
			}
			else
			{
				this.SelectedIndex = Index;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000F744 File Offset: 0x0000D944
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					this.Text = this.listBox.SelectedItem.ToString();
					base.Select(this.Text.Length, 0);
					this.SelectedIndex = 0;
					this.HideSuggestionListBox();
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			finally
			{
				this.CurrentAutoCompleteList.Clear();
				this.CurrentAutoCompleteList_IDAndCode.Clear();
			}
			return result;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000F7F8 File Offset: 0x0000D9F8
		private void ShowSuggests()
		{
			if (this.AllowTextChanged)
			{
				if (this.Text.Length >= this.MinTypedCharacters)
				{
					this.panel.SuspendLayout();
					if (this.Text.Length > 0 && this.oldText == this.Text.Substring(0, this.Text.Length - 1))
					{
						this.UpdateCurrentAutoCompleteList();
					}
					else if (this.oldText.Length > 0 && this.Text == this.oldText.Substring(0, this.oldText.Length - 1))
					{
						this.UpdateCurrentAutoCompleteList();
					}
					else
					{
						this.UpdateCurrentAutoCompleteList();
					}
					if (this.CurrentAutoCompleteList != null && this.CurrentAutoCompleteList.Count > 0)
					{
						this.panel.Show();
						this.panel.BringToFront();
						this.listBox_SelectedIndexChanged(this.listBox, new EventArgs());
						base.Focus();
					}
					else
					{
						this.HideSuggestionListBox();
					}
					this.panel.ResumeLayout(true);
				}
				else
				{
					this.AllowChangedListBox = false;
					this.listBox.SelectedIndex = -1;
					this.AllowChangedListBox = true;
					this.CurrentAutoCompleteList.Clear();
					this.HideSuggestionListBox();
				}
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000F974 File Offset: 0x0000DB74
		private void buildData(string TenTp)
		{
			string rowFilter = "1=1";
			if (TenTp == "" || TenTp.Length > 6)
			{
				this.CurrentAutoCompleteList.Clear();
				this.CurrentAutoCompleteList_IDAndCode.Clear();
			}
			else
			{
				if (TenTp != "" && TenTp.Trim() == "")
				{
					TenTp = " ";
				}
				this.dtData.DefaultView.RowFilter = "1=1";
				if (TenTp.Trim() != "")
				{
					if (TenTp.Length == 1)
					{
						rowFilter = " ShortcutTP like '%" + TenTp + "%' AND ShortcutXP='kx' AND ShortcutQH='kx'";
					}
					if (TenTp.Length == 2)
					{
						rowFilter = " ShortcutTP = '" + TenTp + "' AND ShortcutXP='kx' AND ShortcutQH='kx'";
					}
					if (TenTp.Length == 3)
					{
						rowFilter = string.Concat(new string[]
						{
							" ShortcutTP like '%",
							TenTp.Substring(2, 1),
							"%' AND ShortcutQH = '",
							TenTp.Substring(0, 2),
							"'"
						});
					}
					if (TenTp.Length == 4)
					{
						rowFilter = string.Concat(new string[]
						{
							" ShortcutTP = '",
							TenTp.Substring(2, 2),
							"' AND ShortcutQH = '",
							TenTp.Substring(0, 2),
							"'"
						});
					}
					if (TenTp.Length == 5)
					{
						rowFilter = string.Concat(new string[]
						{
							" ShortcutTP like '%",
							TenTp.Substring(4, 1),
							"%' AND ShortcutXP ='",
							TenTp.Substring(0, 2),
							"' AND ShortcutQH = '",
							TenTp.Substring(2, 2),
							"'"
						});
					}
					if (TenTp.Length == 6)
					{
						rowFilter = string.Concat(new string[]
						{
							" ShortcutTP = '",
							TenTp.Substring(4, 2),
							"' AND ShortcutXP='",
							TenTp.Substring(0, 2),
							"' AND ShortcutQH = '",
							TenTp.Substring(2, 2),
							"'"
						});
					}
					this.dtData.DefaultView.RowFilter = rowFilter;
				}
				this.dtData.AcceptChanges();
				for (int i = 0; i <= this.dtData.DefaultView.Count - 1; i++)
				{
					string item = Utility.sDbnull(this.dtData.DefaultView[i]["Value"], "");
					this.CurrentAutoCompleteList.Add(item);
					this.CurrentAutoCompleteList_IDAndCode.Add(item);
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000FC6E File Offset: 0x0000DE6E
		private void UpdateCurrentAutoCompleteList()
		{
			this.CurrentAutoCompleteList.Clear();
			this.CurrentAutoCompleteList_IDAndCode.Clear();
			this.buildData(this.Text);
			this.UpdateListBoxItems();
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		private void UpdateListBoxItems()
		{
			try
			{
				if (base.TopLevelControl != null)
				{
					this.panel.Width = base.Width + this.ExtraWidth;
					this.panel.Height = this.GetMyHeigh();
					this.panel.Location = this.FindLocation(this) + new Size(0, base.Height);
					if (!base.TopLevelControl.Controls.Contains(this.panel))
					{
						base.TopLevelControl.Controls.Add(this.panel);
					}
					((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000FD80 File Offset: 0x0000DF80
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		private int GetMyHeigh()
		{
			int result;
			if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight && this.MaxHeight > base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y)
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y;
			}
			else if (this.MaxHeight != -1)
			{
				if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight)
				{
					result = this.MaxHeight;
				}
				else
				{
					result = (this.CurrentAutoCompleteList.Count + 1) * 15;
				}
			}
			else
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y;
			}
			return result;
		}

		// Token: 0x04000103 RID: 259
		private ListBox listBox;

		// Token: 0x04000105 RID: 261
		private string oldText;

		// Token: 0x04000106 RID: 262
		public DataTable dtData = new DataTable();

		// Token: 0x04000107 RID: 263
		public bool AllowTextChanged = true;

		// Token: 0x04000108 RID: 264
		public object currentID = null;

		// Token: 0x04000109 RID: 265
		private Panel panel;

		// Token: 0x0400010A RID: 266
		private bool AllowChangedListBox = true;

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060002BB RID: 699
		public delegate void OnSelectionChanged();
	}
}
