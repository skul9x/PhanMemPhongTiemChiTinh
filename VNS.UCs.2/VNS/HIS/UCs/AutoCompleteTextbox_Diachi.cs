using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000006 RID: 6
	public class AutoCompleteTextbox_Diachi : TextBox
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000071 RID: 113 RVA: 0x000051C8 File Offset: 0x000033C8
		// (remove) Token: 0x06000072 RID: 114 RVA: 0x00005204 File Offset: 0x00003404
		public event AutoCompleteTextbox_Diachi.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00005240 File Offset: 0x00003440
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00005257 File Offset: 0x00003457
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00005260 File Offset: 0x00003460
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00005277 File Offset: 0x00003477
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00005280 File Offset: 0x00003480
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00005297 File Offset: 0x00003497
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000052A0 File Offset: 0x000034A0
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000052B7 File Offset: 0x000034B7
		public TextBox txtMyID { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000052C0 File Offset: 0x000034C0
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000052D7 File Offset: 0x000034D7
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000052E0 File Offset: 0x000034E0
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000052F7 File Offset: 0x000034F7
		public TextBox txtMyName { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00005300 File Offset: 0x00003500
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00005317 File Offset: 0x00003517
		public Control txtNext { get; set; }

		// Token: 0x06000081 RID: 129 RVA: 0x00005320 File Offset: 0x00003520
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
			this.listBox.BackColor = Color.FromKnownColor(KnownColor.Control);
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000055C4 File Offset: 0x000037C4
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000055E1 File Offset: 0x000037E1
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000055F4 File Offset: 0x000037F4
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00005611 File Offset: 0x00003811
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00005624 File Offset: 0x00003824
		// (set) Token: 0x06000087 RID: 135 RVA: 0x0000563B File Offset: 0x0000383B
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00005644 File Offset: 0x00003844
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000565B File Offset: 0x0000385B
		public int ExtraWidth { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00005664 File Offset: 0x00003864
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000567B File Offset: 0x0000387B
		public bool CaseSensitive { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00005690 File Offset: 0x00003890
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00005684 File Offset: 0x00003884
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700002F RID: 47
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000056A7 File Offset: 0x000038A7
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000056C0 File Offset: 0x000038C0
		// (set) Token: 0x06000090 RID: 144 RVA: 0x000056D7 File Offset: 0x000038D7
		public int MinTypedCharacters { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000056E0 File Offset: 0x000038E0
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000056F7 File Offset: 0x000038F7
		public char splitChar { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00005700 File Offset: 0x00003900
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00005717 File Offset: 0x00003917
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00005720 File Offset: 0x00003920
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00005740 File Offset: 0x00003940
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00005774 File Offset: 0x00003974
		// (set) Token: 0x06000098 RID: 152 RVA: 0x0000578B File Offset: 0x0000398B
		public string Drug_ID { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000057A0 File Offset: 0x000039A0
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00005794 File Offset: 0x00003994
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000057C0 File Offset: 0x000039C0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000057B7 File Offset: 0x000039B7
		public bool RaiseEvent { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000057E0 File Offset: 0x000039E0
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000057D7 File Offset: 0x000039D7
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005800 File Offset: 0x00003A00
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000057F7 File Offset: 0x000039F7
		public int MaxHeight { get; set; }

		// Token: 0x060000A1 RID: 161 RVA: 0x00005818 File Offset: 0x00003A18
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

		// Token: 0x060000A2 RID: 162 RVA: 0x00005878 File Offset: 0x00003A78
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

		// Token: 0x060000A3 RID: 163 RVA: 0x000059EC File Offset: 0x00003BEC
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00005A48 File Offset: 0x00003C48
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005A7C File Offset: 0x00003C7C
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005ABC File Offset: 0x00003CBC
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

		// Token: 0x060000A7 RID: 167 RVA: 0x00005D10 File Offset: 0x00003F10
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005D1A File Offset: 0x00003F1A
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005D24 File Offset: 0x00003F24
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

		// Token: 0x060000AA RID: 170 RVA: 0x00005D8C File Offset: 0x00003F8C
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					this._Text = this.listBox.SelectedItem.ToString();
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

		// Token: 0x060000AB RID: 171 RVA: 0x00005E40 File Offset: 0x00004040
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

		// Token: 0x060000AC RID: 172 RVA: 0x00005FBC File Offset: 0x000041BC
		private void BuildData(string TenTp)
		{
			if (Utility.DoTrim(TenTp) != "")
			{
				TenTp = TenTp.TrimStart(new char[0]);
			}
			TenTp = TenTp.Replace("'", "");
			string rowFilter = "1=1";
			if (TenTp == "")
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
				if (Utility.DoTrim(TenTp) != "")
				{
					if (Utility.DoTrim(TenTp).Contains(" ") || Utility.CheckUnicode(TenTp) || Utility.DoTrim(TenTp).Length > 6)
					{
						rowFilter = "1=0";
					}
					else if (Utility.DoTrim(TenTp).Contains(" ") || Utility.DoTrim(TenTp).Length > 6)
					{
						rowFilter = string.Concat(new string[]
						{
							" Value like '%",
							TenTp,
							"%' Or ComparedValue like '%",
							TenTp,
							"%'"
						});
					}
					else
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

		// Token: 0x060000AD RID: 173 RVA: 0x00006389 File Offset: 0x00004589
		private void UpdateCurrentAutoCompleteList()
		{
			this.CurrentAutoCompleteList.Clear();
			this.CurrentAutoCompleteList_IDAndCode.Clear();
			this.BuildData(this.Text);
			this.UpdateListBoxItems();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000063B8 File Offset: 0x000045B8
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

		// Token: 0x060000AF RID: 175 RVA: 0x00006498 File Offset: 0x00004698
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000064C8 File Offset: 0x000046C8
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

		// Token: 0x0400002E RID: 46
		private ListBox listBox;

		// Token: 0x04000030 RID: 48
		private string oldText;

		// Token: 0x04000031 RID: 49
		public DataTable dtData = new DataTable();

		// Token: 0x04000032 RID: 50
		public bool AllowTextChanged = true;

		// Token: 0x04000033 RID: 51
		public object currentID = null;

		// Token: 0x04000034 RID: 52
		private Panel panel;

		// Token: 0x04000035 RID: 53
		private bool AllowChangedListBox = true;

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x060000B2 RID: 178
		public delegate void OnSelectionChanged();
	}
}
