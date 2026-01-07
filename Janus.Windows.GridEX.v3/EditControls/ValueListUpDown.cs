using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000FB RID: 251
	[ToolboxItem(true)]
	[DefaultBindingProperty("Value")]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	public class ValueListUpDown : UpDownBase
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x0008F71F File Offset: 0x0008D91F
		public ValueListUpDown()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.a = new GridEXValueListItemCollection();
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x0008F758 File Offset: 0x0008D958
		// (set) Token: 0x06001771 RID: 6001 RVA: 0x0008F760 File Offset: 0x0008D960
		[DefaultValue(null)]
		[Bindable(BindableSupport.Yes)]
		[Browsable(false)]
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.d();
					base.b(true);
					this.OnValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x0008F78C File Offset: 0x0008D98C
		public bool NotInList
		{
			get
			{
				if (this.a != null && this.Text.Length > 0)
				{
					GridEXValueListItem gridEXValueListItem = this.a[this.Text];
					return gridEXValueListItem == null;
				}
				return false;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x0008F7C9 File Offset: 0x0008D9C9
		[Editor(typeof(ValueListEditor), typeof(UITypeEditor))]
		[Description("Represents the GridEXValueListItemCollection associated with the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXValueListItemCollection ValueList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0008F7D1 File Offset: 0x0008D9D1
		internal new GridEXValueListItemCollection a()
		{
			return this.a;
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0008F7D9 File Offset: 0x0008D9D9
		internal void a(GridEXValueListItemCollection A_1)
		{
			if (A_1 != null)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0008F7E8 File Offset: 0x0008D9E8
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (!this.b)
			{
				if (this.Text.Length == 0)
				{
					this.a = null;
				}
				else
				{
					GridEXValueListItem gridEXValueListItem = this.a[this.Text];
					if (gridEXValueListItem != null)
					{
						this.a = gridEXValueListItem.Value;
					}
					else
					{
						this.a = this.Text;
					}
				}
				this.OnValueChanged(e);
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x0008F850 File Offset: 0x0008DA50
		// (set) Token: 0x06001778 RID: 6008 RVA: 0x0008F858 File Offset: 0x0008DA58
		[DefaultValue(true)]
		[Description("Indicates whether the control should auto complete the typed text when there is a partial match in the list.")]
		public bool AutoComplete
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0008F861 File Offset: 0x0008DA61
		private new void b()
		{
			this.c();
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0008F86C File Offset: 0x0008DA6C
		private new void c()
		{
			if (this.a && this.Text.Length > 0)
			{
				string text = this.Text;
				GridEXValueListItem gridEXValueListItem = this.ValueList.a(this.Text);
				if (gridEXValueListItem != null)
				{
					this.Value = gridEXValueListItem.Value;
					this.a.b(this.Text.Length, text.Length);
					return;
				}
				this.a = this.Text;
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0008F8E0 File Offset: 0x0008DAE0
		private void d()
		{
			this.b = true;
			if (this.a.ReplaceValues)
			{
				GridEXValueListItem gridEXValueListItem = this.a[this.a];
				if (gridEXValueListItem != null)
				{
					this.SelectedIndex = this.a.IndexOf(gridEXValueListItem);
					this.Text = gridEXValueListItem.Text;
					if (this.a != null)
					{
						this.a.SelectAll();
					}
					if (this.HasImage)
					{
						try
						{
							if (gridEXValueListItem.Image != null)
							{
								base.Image = gridEXValueListItem.Image;
							}
							else if (gridEXValueListItem.ImageIndex > -1 && base.ImageList != null)
							{
								base.Image = base.ImageList.Images[gridEXValueListItem.ImageIndex];
							}
							else
							{
								base.Image = null;
							}
						}
						catch
						{
						}
					}
					this.b = false;
					return;
				}
			}
			if (JNSDI.a(this.a))
			{
				this.Text = global::a.a("");
			}
			else
			{
				this.Text = JNSDI.a(this.a);
			}
			this.b = false;
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x0008F9F8 File Offset: 0x0008DBF8
		// (set) Token: 0x0600177D RID: 6013 RVA: 0x0008FA00 File Offset: 0x0008DC00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int SelectedIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a == -1)
					{
						this.Value = null;
						return;
					}
					this.Value = this.a[this.a].Value;
				}
			}
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x0008FA3F File Offset: 0x0008DC3F
		protected override void UpButton()
		{
			if (this.a > 0)
			{
				this.SelectedIndex--;
				return;
			}
			if (this.a == -1)
			{
				this.SelectedIndex = this.a.Count - 1;
			}
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x0008FA75 File Offset: 0x0008DC75
		protected override void DownButton()
		{
			if (this.a < this.a.Count - 1)
			{
				this.SelectedIndex++;
			}
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0008FA9C File Offset: 0x0008DC9C
		internal void a(char A_1)
		{
			if (this.a != null)
			{
				if (this.a.Mask.Length == 0)
				{
					this.Text = A_1.ToString(Application.CurrentCulture);
					this.a.SelectionStart = this.Text.Length;
					this.a.ScrollToCaret();
					this.b();
					return;
				}
				this.a.Text = global::a.a("");
				this.a.a(A_1);
				this.b();
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x0008FB25 File Offset: 0x0008DD25
		protected override TextBox DefaultEditControl
		{
			get
			{
				this.a(new JNSCR());
				return this.a;
			}
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0008FB38 File Offset: 0x0008DD38
		protected override void OnUpDownStyleChanged()
		{
			if (base.UpDownStyle == UpDownStyle.UpDownCombo)
			{
				if (this.e() == null)
				{
					this.a(new JNSCR());
				}
			}
			else if (this.e() != null)
			{
				this.a(null);
			}
			base.EditControl = this.e();
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0008FB72 File Offset: 0x0008DD72
		private JNSCR e()
		{
			return this.a;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0008FB7C File Offset: 0x0008DD7C
		private void a(JNSCR A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.a));
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(new EventHandler(this.a));
					this.a.MaxLength = base.MaxLength;
					this.a.CharacterCasing = this.CharacterCasing;
				}
			}
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x0008FBF9 File Offset: 0x0008DDF9
		private void a(object A_1, EventArgs A_2)
		{
			this.b();
		}

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06001786 RID: 6022 RVA: 0x0008FC01 File Offset: 0x0008DE01
		// (remove) Token: 0x06001787 RID: 6023 RVA: 0x0008FC14 File Offset: 0x0008DE14
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(ValueListUpDown.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(ValueListUpDown.b, value);
			}
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0008FC28 File Offset: 0x0008DE28
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ValueListUpDown.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x040008DD RID: 2269
		private new object a;

		// Token: 0x040008DE RID: 2270
		private new GridEXValueListItemCollection a;

		// Token: 0x040008DF RID: 2271
		private new bool a = true;

		// Token: 0x040008E0 RID: 2272
		private new bool b;

		// Token: 0x040008E1 RID: 2273
		private new int a = -1;

		// Token: 0x040008E2 RID: 2274
		private new JNSCR a;

		// Token: 0x040008E3 RID: 2275
		private new static object b = new object();
	}
}
