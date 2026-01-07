using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000008 RID: 8
	public class AutoCompleteTextbox : TextBox
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000088 RID: 136 RVA: 0x00004620 File Offset: 0x00002820
		// (remove) Token: 0x06000089 RID: 137 RVA: 0x0000465C File Offset: 0x0000285C
		public event AutoCompleteTextbox.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600008A RID: 138 RVA: 0x00004698 File Offset: 0x00002898
		// (remove) Token: 0x0600008B RID: 139 RVA: 0x000046D4 File Offset: 0x000028D4
		public event AutoCompleteTextbox.OnEnterMe _OnEnterMe;

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004710 File Offset: 0x00002910
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004727 File Offset: 0x00002927
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004730 File Offset: 0x00002930
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004747 File Offset: 0x00002947
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004750 File Offset: 0x00002950
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004767 File Offset: 0x00002967
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004770 File Offset: 0x00002970
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00004787 File Offset: 0x00002987
		public TextBox txtMyID { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004790 File Offset: 0x00002990
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000047A7 File Offset: 0x000029A7
		public TextBox txtMyCode { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000047B0 File Offset: 0x000029B0
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000047C7 File Offset: 0x000029C7
		public TextBox txtMyName { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000047D0 File Offset: 0x000029D0
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000047E7 File Offset: 0x000029E7
		public Control txtNext { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000047F0 File Offset: 0x000029F0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004807 File Offset: 0x00002A07
		public object MyID { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004810 File Offset: 0x00002A10
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00004827 File Offset: 0x00002A27
		public string MyCode { get; set; }

		// Token: 0x0600009E RID: 158 RVA: 0x00004830 File Offset: 0x00002A30
		public AutoCompleteTextbox()
		{
			this.MinTypedCharacters = 2;
			this.ExtraWidth = 0;
			this.MaxHeight = -1;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
			this.DefaultCode = "-1";
			this.DefaultID = "-1";
			this.splitChar = '@';
			this.splitCharIDAndCode = '#';
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
			this.CompareNoID = true;
			this.TakeCode = false;
			this.FillValueAfterSelect = false;
			this.CaseSensitive = false;
			this.AutoCompleteList = new List<string>();
			this.listBox = new ListBox();
			this.listBox.Name = "SuggestionListBox";
			this.listBox.Font = this.Font;
			this.listBox.Visible = true;
			this.listBox.BackColor = Color.FromArgb(192, 255, 255);
			this.listBox.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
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

		// Token: 0x0600009F RID: 159 RVA: 0x00004B2F File Offset: 0x00002D2F
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004B6E File Offset: 0x00002D6E
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004B98 File Offset: 0x00002D98
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004BB5 File Offset: 0x00002DB5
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004BC8 File Offset: 0x00002DC8
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004BE5 File Offset: 0x00002DE5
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004BF8 File Offset: 0x00002DF8
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004C0F File Offset: 0x00002E0F
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004C18 File Offset: 0x00002E18
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004C2F File Offset: 0x00002E2F
		public bool CaseSensitive { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004C38 File Offset: 0x00002E38
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00004C4F File Offset: 0x00002E4F
		public bool TakeCode { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004C58 File Offset: 0x00002E58
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00004C6F File Offset: 0x00002E6F
		public bool CompareNoID { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004C78 File Offset: 0x00002E78
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00004C8F File Offset: 0x00002E8F
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004C98 File Offset: 0x00002E98
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00004CAF File Offset: 0x00002EAF
		public int ExtraWidth { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004CB8 File Offset: 0x00002EB8
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00004CCF File Offset: 0x00002ECF
		public char splitChar { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004CD8 File Offset: 0x00002ED8
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00004CEF File Offset: 0x00002EEF
		public string DefaultID { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004CF8 File Offset: 0x00002EF8
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00004D0F File Offset: 0x00002F0F
		public string DefaultCode { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004D18 File Offset: 0x00002F18
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004D2F File Offset: 0x00002F2F
		public char splitCharIDAndCode { get; set; }

		// Token: 0x1700003F RID: 63
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004D38 File Offset: 0x00002F38
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004D54 File Offset: 0x00002F54
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004D74 File Offset: 0x00002F74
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004DA8 File Offset: 0x00002FA8
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00004DBF File Offset: 0x00002FBF
		public string Drug_ID { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00004DD4 File Offset: 0x00002FD4
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00004DC8 File Offset: 0x00002FC8
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004DF4 File Offset: 0x00002FF4
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00004DEB File Offset: 0x00002FEB
		public bool RaiseEvent { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004E14 File Offset: 0x00003014
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00004E0B File Offset: 0x0000300B
		public bool RaiseEventEnter { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004E34 File Offset: 0x00003034
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004E2B File Offset: 0x0000302B
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004E54 File Offset: 0x00003054
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00004E4B File Offset: 0x0000304B
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004E74 File Offset: 0x00003074
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00004E6B File Offset: 0x0000306B
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004E94 File Offset: 0x00003094
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00004E8B File Offset: 0x0000308B
		public int MaxHeight { get; set; }

		// Token: 0x060000CC RID: 204 RVA: 0x00004EAC File Offset: 0x000030AC
		public void ClearMe()
		{
			this.AllowTextChanged = false;
			base.Clear();
			this.AllowChangedListBox = false;
			this.listBox.SelectedIndex = -1;
			this.AllowChangedListBox = true;
			this.CurrentAutoCompleteList.Clear();
			this.setDefaultValue();
			this.AllowTextChanged = true;
			this.HideSuggestionListBox();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004F40 File Offset: 0x00003140
		public void SetId(object _Id)
		{
			try
			{
				this.MyID = _Id;
				List<string> list = (from q in this.AutoCompleteList
				where q.Contains(Utility.DoTrim(_Id.ToString()) + "#")
				select q).ToList<string>();
				if (list.Count > 0)
				{
					this.try2getName(list.First<string>());
				}
				else
				{
					this.setDefaultValue();
					this._Text = "";
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005020 File Offset: 0x00003220
		public void SetCode(object code)
		{
			try
			{
				this.MyCode = code.ToString();
				List<string> list = (from q in this.AutoCompleteList
				where q.Contains("#" + Utility.DoTrim(code.ToString()) + "@")
				select q).ToList<string>();
				if (list.Count > 0)
				{
					this.try2getName(list.First<string>());
				}
				else
				{
					this.setDefaultValue();
					this._Text = "";
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000050C4 File Offset: 0x000032C4
		private void try2getName(string value)
		{
			try
			{
				string[] array = value.Split(new char[]
				{
					'#'
				});
				string[] array2 = array[1].Split(new char[]
				{
					'@'
				});
				if (array.Count<string>() == 2)
				{
					if (this.txtMyID != null)
					{
						this.txtMyID.Text = array[0];
					}
					if (this.txtMyID_Edit != null)
					{
						this.txtMyID_Edit.Text = array[0];
					}
					this.MyID = array[0];
				}
				if (array2.Count<string>() >= 2)
				{
					if (this.txtMyCode != null)
					{
						this.txtMyCode.Text = array2[0];
					}
					if (this.txtMyCode_Edit != null)
					{
						this.txtMyCode_Edit.Text = array2[0];
					}
					this.MyCode = array2[0];
					this._Text = array2[1];
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000051C8 File Offset: 0x000033C8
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

		// Token: 0x060000D1 RID: 209 RVA: 0x00005228 File Offset: 0x00003428
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if ((args.Control && args.KeyCode == Keys.D) || args.KeyCode == Keys.Delete)
			{
				this._Text = "";
				this.setDefaultValue();
				if (this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
				this.HideSuggestionListBox();
			}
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
				if (this.RaiseEventEnter && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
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

		// Token: 0x060000D2 RID: 210 RVA: 0x00005424 File Offset: 0x00003624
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

		// Token: 0x060000D3 RID: 211 RVA: 0x00005480 File Offset: 0x00003680
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000054B4 File Offset: 0x000036B4
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000054F4 File Offset: 0x000036F4
		private void listBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowChangedListBox && base.TopLevelControl.Controls.Contains(this.panel))
				{
					if (this.AllowChangedListBox && (this.CurrentAutoCompleteList.Count <= 0 || this.listBox.SelectedItem == null))
					{
						this.setDefaultValue();
						if (this.txtMyName != null)
						{
							this.txtMyName.Clear();
						}
						if (this.txtMyName_Edit != null)
						{
							this.txtMyName_Edit.Clear();
						}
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
							this.MyID = array[0];
							this.MyCode = array[1];
							if (this.txtMyName != null)
							{
								this.txtMyName.Text = this.listBox.SelectedItem.ToString();
							}
							if (this.txtMyName_Edit != null)
							{
								this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
							}
						}
						if (this.RaiseEvent && this._OnSelectionChanged != null)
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

		// Token: 0x060000D6 RID: 214 RVA: 0x00005728 File Offset: 0x00003928
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005764 File Offset: 0x00003964
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000057A0 File Offset: 0x000039A0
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

		// Token: 0x060000D9 RID: 217 RVA: 0x00005808 File Offset: 0x00003A08
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					if (this.CurrentAutoCompleteList.Count != this.CurrentAutoCompleteList_IDAndCode.Count)
					{
						return false;
					}
					string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
					{
						this.splitCharIDAndCode
					});
					if (this.TakeCode)
					{
						array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
						{
							this.splitCharIDAndCode
						});
						if (array.Length > 1)
						{
							this.Text = array[1];
						}
					}
					else
					{
						this.Text = this.listBox.SelectedItem.ToString();
					}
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
						this.MyID = array[0];
						this.MyCode = array[1];
						if (this.txtMyName != null)
						{
							this.txtMyName.Text = this.listBox.SelectedItem.ToString();
						}
						if (this.txtMyName_Edit != null)
						{
							this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
						}
					}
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

		// Token: 0x060000DA RID: 218 RVA: 0x00005A78 File Offset: 0x00003C78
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
					if (Utility.DoTrim(this.Text) == "")
					{
						this.setDefaultValue();
					}
				}
				else
				{
					this.AllowChangedListBox = false;
					this.listBox.SelectedIndex = -1;
					this.AllowChangedListBox = true;
					this.CurrentAutoCompleteList.Clear();
					this.setDefaultValue();
					this.HideSuggestionListBox();
				}
				if (Utility.DoTrim(this.Text) == "" && this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005C58 File Offset: 0x00003E58
		public void setDefaultValue()
		{
			if (this.txtMyID != null)
			{
				this.txtMyID.Text = this.DefaultID;
			}
			if (this.txtMyID_Edit != null)
			{
				this.txtMyID_Edit.Text = this.DefaultID;
			}
			if (this.txtMyCode != null)
			{
				this.txtMyCode.Text = this.DefaultCode;
			}
			if (this.txtMyCode_Edit != null)
			{
				this.txtMyCode_Edit.Text = this.DefaultCode;
			}
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005CFC File Offset: 0x00003EFC
		private void UpdateCurrentAutoCompleteList()
		{
			this.CurrentAutoCompleteList.Clear();
			this.CurrentAutoCompleteList_IDAndCode.Clear();
			string text = Utility.DoTrim(this.Text);
			if (text == "")
			{
				text = " ";
			}
			foreach (string text2 in this.AutoCompleteList)
			{
				string text3 = text2;
				if (this.CompareNoID && text2.IndexOf("#") >= 0)
				{
					text3 = text2.Split(new char[]
					{
						'#'
					})[1];
				}
				string[] array = text2.Split(new char[]
				{
					this.splitChar
				});
				if (array.Length > 1)
				{
					if (this.CaseSensitive)
					{
						if (text3.IndexOf(text) > -1)
						{
							this.CurrentAutoCompleteList.Add(array[1]);
							this.CurrentAutoCompleteList_IDAndCode.Add(array[0]);
						}
					}
					else if (text3.ToLower().IndexOf(text.ToLower()) > -1)
					{
						this.CurrentAutoCompleteList.Add(array[1]);
						this.CurrentAutoCompleteList_IDAndCode.Add(array[0]);
					}
				}
			}
			if (this.CurrentAutoCompleteList.Count <= 0)
			{
				this.setDefaultValue();
			}
			this.UpdateListBoxItems();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005EB4 File Offset: 0x000040B4
		private void UpdateListBoxItems()
		{
			try
			{
				if (base.TopLevelControl != null)
				{
					this.panel.Width = base.Width + this.ExtraWidth;
					this.panel.Location = this.FindLocation(this) + new Size(0, base.Height);
					this.panel.Height = this.GetMyHeigh();
					if (!base.TopLevelControl.Controls.Contains(this.panel))
					{
						base.TopLevelControl.Controls.Add(this.panel);
					}
					if (this.CurrentAutoCompleteList.Count <= 0)
					{
						this.setDefaultValue();
					}
					((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005FAC File Offset: 0x000041AC
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005FDC File Offset: 0x000041DC
		private int GetMyHeigh()
		{
			int result;
			if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight || this.MaxHeight > base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y)
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y;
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
				result = base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y;
			}
			return result;
		}

		// Token: 0x04000036 RID: 54
		private ListBox listBox;

		// Token: 0x04000039 RID: 57
		private string oldText;

		// Token: 0x0400003A RID: 58
		public DataTable dtData = null;

		// Token: 0x0400003B RID: 59
		public bool AllowTextChanged = true;

		// Token: 0x0400003C RID: 60
		public object currentID = null;

		// Token: 0x0400003D RID: 61
		private Panel panel;

		// Token: 0x0400003E RID: 62
		private bool _RaiseEvent_old;

		// Token: 0x0400003F RID: 63
		private bool RaiseEventEnter_old;

		// Token: 0x04000040 RID: 64
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x04000041 RID: 65
		private bool AllowChangedListBox = true;

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x060000E1 RID: 225
		public delegate void OnSelectionChanged();

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x060000E5 RID: 229
		public delegate void OnEnterMe();
	}
}
