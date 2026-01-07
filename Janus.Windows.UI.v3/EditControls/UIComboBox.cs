using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000026 RID: 38
	[LookupBindingProperties("DataSource", "DisplayMember", "ValueMember", "SelectedValue")]
	[ToolboxItem(true)]
	[DefaultEvent("SelectedIndexChanged")]
	[DefaultBindingProperty("SelectedValue")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	public class UIComboBox : UIComboBase
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x000265E4 File Offset: 0x000247E4
		public UIComboBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.a();
			this.a = new UIComboBoxItemCollection(this);
			this.a.a(this.a);
			this.Text = global::a.a("");
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002665E File Offset: 0x0002485E
		internal UIComboBox(UIComboBoxItemCollection baseItems)
		{
			this.a();
			this.a = baseItems;
			this.a.a(baseItems);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002669B File Offset: 0x0002489B
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
			}
			this.h();
			base.Dispose(disposing);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000266DA File Offset: 0x000248DA
		private new void a()
		{
			this.a = new Container();
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000266E8 File Offset: 0x000248E8
		protected internal override void DropListControl(bool setCapture)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			this.OnDroppingDown(cancelEventArgs);
			if (cancelEventArgs.Cancel)
			{
				return;
			}
			base.DropListControl(setCapture);
			if (this.a != null)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
				clientRectangle.Height--;
				this.a.Font = base.DropListFont;
				this.a.RightToLeft = this.RightToLeft;
				this.a.a(base.ImageList);
				this.a.b(base.FlatBorderColor);
				this.a.b(base.SelectedItemFormatStyle);
				this.a.a(base.ItemsFormatStyle);
				this.a.a(this.SelectedItem);
				this.a.ForeColor = base.ControlAppearance.WindowTextColor;
				this.a.c(base.ControlAppearance.WindowColor);
				this.a.a(base.MaxDropDownItems);
				this.a.b(base.MaxDropDownWidth);
				this.a.a(base.UseThemes);
				this.a.a(base.VisualStyle);
				this.a.a(base.Office2007ColorScheme);
				this.a.a(base.Office2007CustomColor);
				this.a.a(clientRectangle, this);
				if (!base.Capture)
				{
					JNSBD.a(this.a, true);
					return;
				}
				JNSBD.a(this.a, setCapture);
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002687E File Offset: 0x00024A7E
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled && !base.ReadOnly)
			{
				this.InternalProcessChar(e.KeyChar);
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000268A4 File Offset: 0x00024AA4
		private new void b()
		{
			UIComboBoxItem uicomboBoxItem = this.Items[this.Text];
			if (uicomboBoxItem != null && uicomboBoxItem.Value == this.SelectedValue && (uicomboBoxItem.Value == null || uicomboBoxItem.Value.Equals(this.SelectedValue)))
			{
				return;
			}
			UIComboBoxItem uicomboBoxItem2 = null;
			if (this.d != null)
			{
				uicomboBoxItem2 = this.Items[this.SelectedValue];
			}
			this.a = uicomboBoxItem2;
			if (uicomboBoxItem == null)
			{
				this.a = false;
				if (base.ComboStyle == ComboStyle.Combo)
				{
					if (this.Text.Length == 0)
					{
						this.SelectedValue = null;
					}
					else
					{
						this.SelectedValue = this.Text;
					}
				}
				else
				{
					this.SelectedIndex = -1;
				}
				this.a = true;
				return;
			}
			if (uicomboBoxItem2 != null && string.Compare(uicomboBoxItem2.Text, uicomboBoxItem.Text, true) == 0)
			{
				return;
			}
			if (uicomboBoxItem.Value != this.d)
			{
				if (uicomboBoxItem != this.SelectedItem)
				{
					this.SelectedItem = uicomboBoxItem;
				}
				else
				{
					this.SelectedValue = uicomboBoxItem.Value;
				}
				base.Invalidate();
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000269A4 File Offset: 0x00024BA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal override void OnCancelChanges(EventArgs e)
		{
			this.b = false;
			if (this.SelectedValue != null)
			{
				UIComboBoxItem selectedItem = this.Items[this.SelectedValue];
				this.SelectedItem = selectedItem;
			}
			else if (this.SelectedItem != null && this.SelectedItem.Value != null)
			{
				this.SelectedItem = null;
				base.Text = global::a.a("");
			}
			this.b = true;
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00026A0E File Offset: 0x00024C0E
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal override void OnAcceptChanges(EventArgs e)
		{
			if (!base.DroppedDown)
			{
				if (this.g)
				{
					TextBox textBox = this.a;
				}
				this.b();
				return;
			}
			if (this.a != null)
			{
				this.a.c(false);
				return;
			}
			base.DroppedDown = false;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00026A4C File Offset: 0x00024C4C
		protected internal override void OnDropHide(bool cancel)
		{
			this.a.c(cancel);
			if (!cancel)
			{
				if (this.a != null && this.a)
				{
					base.a(0, this.Text.Length);
					JNSBD.a(this.a);
				}
				if (this.a.k() != null)
				{
					this.a.k().a(this.Items);
				}
				this.SelectedItem = this.a.k();
				if (this.a != null)
				{
					base.a(0, this.Text.Length);
				}
			}
			else if (this.a != null)
			{
				base.Text = this.a.Text;
				if (this.a.Image != null)
				{
					base.a(this.a.Image);
				}
				else
				{
					base.a(this.a.ImageIndex);
					base.a(this.a.ImageKey);
				}
			}
			base.OnDropHide(cancel);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00026B48 File Offset: 0x00024D48
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (base.DroppedDown)
			{
				try
				{
					JNSBD.a(this.a, true);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00026B88 File Offset: 0x00024D88
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (!this.h)
			{
				UIComboBoxItem uicomboBoxItem;
				if (this.Text.Length == 0)
				{
					uicomboBoxItem = null;
				}
				else
				{
					uicomboBoxItem = this.Items[this.Text];
				}
				if (uicomboBoxItem == null)
				{
					if (!base.DroppedDown)
					{
						this.a = null;
					}
					base.Invalidate();
				}
				else if (uicomboBoxItem != this.a)
				{
					if (!base.DroppedDown)
					{
						this.a = uicomboBoxItem;
					}
					base.Invalidate();
				}
				if (!this.i)
				{
					this.OnChange(EventArgs.Empty);
				}
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00026C14 File Offset: 0x00024E14
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Prior:
			case Keys.Next:
			case Keys.Up:
			case Keys.Down:
				return true;
			case Keys.Left:
			case Keys.Right:
				return base.ComboStyle == ComboStyle.DropDownList || base.IsInputKey(keyData);
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00026C6C File Offset: 0x00024E6C
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled || base.ReadOnly)
			{
				return;
			}
			switch (e.KeyData)
			{
			case Keys.Prior:
				if (this.a != null)
				{
					this.c(7);
				}
				else
				{
					this.c(8);
				}
				e.Handled = true;
				break;
			case Keys.Next:
				if (this.a != null)
				{
					this.b(7);
				}
				else
				{
					this.b(8);
				}
				e.Handled = true;
				return;
			case Keys.End:
				if (base.ComboStyle == ComboStyle.DropDownList)
				{
					this.b(this.Items.Count);
					e.Handled = true;
					return;
				}
				break;
			case Keys.Home:
				if (base.ComboStyle == ComboStyle.DropDownList || base.DroppedDown)
				{
					this.c(this.Items.Count);
					e.Handled = true;
					return;
				}
				break;
			case Keys.Left:
				if (base.y() == EditStyle.DropDownList)
				{
					this.c(1);
					e.Handled = true;
					return;
				}
				break;
			case Keys.Up:
				this.c(1);
				e.Handled = true;
				return;
			case Keys.Right:
				if (base.y() == EditStyle.DropDownList)
				{
					this.b(1);
					e.Handled = true;
					return;
				}
				break;
			case Keys.Down:
				this.b(1);
				e.Handled = true;
				return;
			default:
				return;
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00026DA1 File Offset: 0x00024FA1
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return (base.DroppedDown && this.a != null && this.a.DropedProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060007B9 RID: 1977 RVA: 0x00026DCA File Offset: 0x00024FCA
		// (remove) Token: 0x060007BA RID: 1978 RVA: 0x00026DDD File Offset: 0x00024FDD
		[Description("Event fired when the DatesSource property of the UIComboBox has changed.")]
		public event EventHandler DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(UIComboBox.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIComboBox.a, value);
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00026DF0 File Offset: 0x00024FF0
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIComboBox.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00026E1E File Offset: 0x0002501E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the items in the control")]
		public UIComboBoxItemCollection Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00026E26 File Offset: 0x00025026
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00026E2E File Offset: 0x0002502E
		[Description("Specifies whether the items in the combo box are sorted. ")]
		[DefaultValue(false)]
		public bool Sorted
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (this.c)
					{
						this.a.Sort();
						return;
					}
					this.a.a();
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00026E5F File Offset: 0x0002505F
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00026E67 File Offset: 0x00025067
		[Description("The data source for the dropdown list.")]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[Category("Data")]
		[AttributeProvider(typeof(IListSource))]
		[DefaultValue(null)]
		public object DataSource
		{
			get
			{
				return this.b;
			}
			set
			{
				base.a(value == null);
				this.a(value, this.c, true);
				this.OnDataSourceChanged(EventArgs.Empty);
				if (value == null)
				{
					this.DataMember = global::a.a("");
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00026E9F File Offset: 0x0002509F
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00026EA7 File Offset: 0x000250A7
		[Description("Specifies whether a change in the SelectedValue of the control changes the position in the CurrencyManager the control is bound to.")]
		[DefaultValue(false)]
		public bool SelectInDataSource
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00026EB9 File Offset: 0x000250B9
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00026ECF File Offset: 0x000250CF
		public override Cursor Cursor
		{
			get
			{
				if (base.DroppedDown)
				{
					return Cursors.Arrow;
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00026ED8 File Offset: 0x000250D8
		private new bool a(BindingMemberInfo A_1)
		{
			if (this.a == null)
			{
				return false;
			}
			PropertyDescriptorCollection itemProperties = this.a.GetItemProperties();
			int count = itemProperties.Count;
			bool result = false;
			for (int i = 0; i < count; i++)
			{
				if (!typeof(IList).IsAssignableFrom(itemProperties[i].PropertyType) && string.Compare(itemProperties[i].Name, A_1.BindingField, true) == 0)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00026F4D File Offset: 0x0002514D
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00026F5C File Offset: 0x0002515C
		[DefaultValue("")]
		[Description("Specifies the property of the data source from which to draw the value.")]
		[Category("Data")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		public string ValueMember
		{
			get
			{
				return this.a.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.a))
				{
					if (!base.e())
					{
						if (this.DataMember.Length == 0)
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.a = bindingMemberInfo;
						if (this.a != null)
						{
							this.d = this.a.Value;
						}
						this.e();
						return;
					}
					this.a = bindingMemberInfo;
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00026FEA File Offset: 0x000251EA
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00026FF8 File Offset: 0x000251F8
		[Description("Specifies the property of the data source whose contents you want to display.")]
		[DefaultValue("")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Category("Data")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		public string DisplayMember
		{
			get
			{
				return this.b.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.b))
				{
					if (!base.e())
					{
						if (this.DataMember.Length == 0)
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						if (this.d() != null)
						{
							int length = value.Length;
						}
						this.b = bindingMemberInfo;
						this.e();
						return;
					}
					this.b = bindingMemberInfo;
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0002707E File Offset: 0x0002527E
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0002708C File Offset: 0x0002528C
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design", typeof(UITypeEditor))]
		[Category("Data")]
		[Description("The name of a list in a data source for which the drop down list displays its data.")]
		[DefaultValue("")]
		public string DataMember
		{
			get
			{
				return this.c.BindingMember;
			}
			set
			{
				BindingMemberInfo bindingMemberInfo = this.c;
				try
				{
					if (base.e())
					{
						this.c = new BindingMemberInfo(value);
					}
					this.a(this.b, new BindingMemberInfo(value), false);
				}
				catch (Exception ex)
				{
					this.c = bindingMemberInfo;
					throw ex;
				}
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000270E4 File Offset: 0x000252E4
		private new void a(object A_1, BindingMemberInfo A_2, bool A_3)
		{
			if (base.e())
			{
				base.a(A_1 == null);
			}
			bool flag = this.b != A_1;
			bool flag2 = !this.c.Equals(A_2);
			if (A_3 || flag || flag2)
			{
				if (this.b is IComponent)
				{
					((IComponent)this.b).Disposed -= this.b;
				}
				this.b = A_1;
				this.c = A_2;
				if (this.b is IComponent)
				{
					((IComponent)this.b).Disposed += this.b;
				}
				CurrencyManager currencyManager = null;
				if (A_1 != null && this.e && this.g() != null && A_1 != Convert.DBNull)
				{
					currencyManager = (CurrencyManager)this.g()[A_1, A_2.BindingMember];
				}
				if (this.a != currencyManager)
				{
					this.a = currencyManager;
				}
				if (flag || flag2 || A_3)
				{
					this.a(this.a);
				}
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000271F4 File Offset: 0x000253F4
		internal new bool c()
		{
			return this.d().List != null && typeof(IBindingList).IsAssignableFrom(this.d().List.GetType()) && ((IBindingList)this.d().List).SupportsChangeNotification;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00027248 File Offset: 0x00025448
		protected CurrencyManager CurrencyManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00027250 File Offset: 0x00025450
		internal CurrencyManager d()
		{
			return this.b;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00027258 File Offset: 0x00025458
		internal new void a(CurrencyManager A_1)
		{
			if (this.b != A_1)
			{
				if (this.SelectedItem == null)
				{
					base.Text = global::a.a("");
				}
				this.h();
				this.b = A_1;
				if (this.b != null)
				{
					if (this.a != null)
					{
						this.a.a = this;
					}
					this.a = this.d().List;
				}
				else
				{
					this.a = null;
				}
				this.e();
				this.i();
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000272D8 File Offset: 0x000254D8
		internal new void e()
		{
			this.Items.c();
			if (this.d() == null)
			{
				if (this.SelectedItem != null && !this.Items.Contains(this.SelectedItem.Value))
				{
					this.a = null;
				}
				return;
			}
			try
			{
				this.a.a();
				int i = 0;
				while (i < this.d().Count)
				{
					object obj = this.b.List[i];
					if (!(obj is DataRowView))
					{
						goto IL_73;
					}
					DataRowView dataRowView = (DataRowView)obj;
					if (!dataRowView.IsNew)
					{
						goto IL_73;
					}
					IL_96:
					i++;
					continue;
					IL_73:
					UIComboBoxItem a_ = new UIComboBoxItem(this.d().List[i]);
					this.a.a(a_);
					goto IL_96;
				}
				if (this.c)
				{
					this.a.Sort();
				}
				if (this.a.Count > 0)
				{
					if (this.SelectedValue != null)
					{
						UIComboBoxItem uicomboBoxItem = this.Items[this.d];
						if (this.a == null)
						{
							if (uicomboBoxItem == null && this.SelectInDataSource)
							{
								uicomboBoxItem = this.a[0];
							}
							else
							{
								this.b = false;
							}
							this.SelectedItem = uicomboBoxItem;
							this.b = true;
						}
						else
						{
							this.a = uicomboBoxItem;
							if (uicomboBoxItem != null)
							{
								base.Text = uicomboBoxItem.Text;
							}
							else
							{
								base.Text = global::a.a("");
							}
						}
					}
					else if (this.SelectInDataSource)
					{
						this.SelectedItem = this.a[0];
					}
					else
					{
						base.Text = global::a.a("");
					}
				}
				if (this.a != null && this.a.r())
				{
					this.a.d(this.a.l().Width);
				}
			}
			catch
			{
				this.a(null);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000274C0 File Offset: 0x000256C0
		private new void a(object A_1, ItemChangedEventArgs A_2)
		{
			if (base.InvokeRequired)
			{
				JNSAE method = new JNSAE(this.a);
				base.Invoke(method, new object[]
				{
					A_2
				});
				Thread.Sleep(0);
				return;
			}
			this.a(A_2);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00027504 File Offset: 0x00025704
		private void f()
		{
			if (this.d && this.a != null)
			{
				if (this.a != null)
				{
					this.CurrencyManager.Position = this.a.b;
					return;
				}
				if (this.CurrencyManager.Count > 0)
				{
					this.CurrencyManager.Position = 0;
					return;
				}
				this.CurrencyManager.Position = -1;
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00027568 File Offset: 0x00025768
		private new void a(object A_1, EventArgs A_2)
		{
			if (this.d)
			{
				UIComboBoxItem uicomboBoxItem = this.Items.a(this.d().Position);
				if (uicomboBoxItem != null)
				{
					this.SelectedItem = uicomboBoxItem;
				}
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000275A0 File Offset: 0x000257A0
		internal new object a(UIComboBoxItem A_1)
		{
			if (this.b == null)
			{
				return null;
			}
			if (this.Items.a)
			{
				return this.b.List[A_1.a];
			}
			return this.b.List[A_1.b];
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x000275F1 File Offset: 0x000257F1
		private new void a(ItemChangedEventArgs A_1)
		{
			if (this.a != null && this.b != null && this.c() && this.a == this.b.List)
			{
				return;
			}
			this.e();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00027628 File Offset: 0x00025828
		private new void a(ListChangedEventArgs A_1)
		{
			switch (A_1.ListChangedType)
			{
			case ListChangedType.Reset:
				this.e();
				return;
			case ListChangedType.ItemAdded:
				break;
			case ListChangedType.ItemDeleted:
			{
				if (this.Items.a)
				{
					this.e();
					return;
				}
				UIComboBoxItem uicomboBoxItem = this.a(A_1.NewIndex);
				if (uicomboBoxItem != null)
				{
					this.Items.b(uicomboBoxItem);
					uicomboBoxItem.DataRow = null;
					return;
				}
				return;
			}
			case ListChangedType.ItemMoved:
				if (A_1.OldIndex >= 0)
				{
					UIComboBoxItem uicomboBoxItem2 = this.a(A_1.OldIndex);
					if (uicomboBoxItem2 != null)
					{
						this.Items.a(uicomboBoxItem2, A_1.NewIndex);
						return;
					}
					return;
				}
				break;
			case ListChangedType.ItemChanged:
				if (this.SelectedItem != null)
				{
					this.SelectedValue = this.SelectedItem.Value;
					base.Text = this.SelectedItem.Text;
					return;
				}
				return;
			default:
				return;
			}
			if (this.Items.a)
			{
				this.e();
				return;
			}
			object obj = this.d().List[A_1.NewIndex];
			if (obj is DataRowView)
			{
				DataRowView dataRowView = (DataRowView)obj;
				if (dataRowView.IsNew)
				{
					return;
				}
			}
			UIComboBoxItem a_ = new UIComboBoxItem(obj);
			this.Items.a(A_1.NewIndex, a_);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00027754 File Offset: 0x00025954
		private new void a(object A_1, ListChangedEventArgs A_2)
		{
			if (base.InvokeRequired)
			{
				JNSAD method = new JNSAD(this.a);
				base.Invoke(method, new object[]
				{
					A_2
				});
				Thread.Sleep(0);
				return;
			}
			this.a(A_2);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00027798 File Offset: 0x00025998
		private new UIComboBoxItem a(int A_1)
		{
			foreach (object obj in this.Items)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				if (uicomboBoxItem.b == A_1)
				{
					return uicomboBoxItem;
				}
			}
			return null;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000277FC File Offset: 0x000259FC
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
			this.a(this.BindingContext);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00027811 File Offset: 0x00025A11
		private new BindingContext g()
		{
			return this.a;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00027819 File Offset: 0x00025A19
		private new void a(BindingContext A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e = true;
				this.a(this.DataSource, this.c, true);
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00027848 File Offset: 0x00025A48
		internal new string a(object A_1)
		{
			if (this.DisplayMember != global::a.a("") && this.d() != null)
			{
				PropertyDescriptorCollection itemProperties = this.d().GetItemProperties();
				PropertyDescriptor propertyDescriptor = itemProperties.Find(this.DisplayMember, true);
				if (propertyDescriptor == null)
				{
					return A_1.ToString();
				}
				object obj = null;
				if (A_1 != null)
				{
					obj = propertyDescriptor.GetValue(A_1);
				}
				if (obj == DBNull.Value)
				{
					return global::a.a("");
				}
				if (obj != null)
				{
					return obj.ToString();
				}
			}
			else if (A_1 != null)
			{
				return A_1.ToString();
			}
			return global::a.a("");
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000278D8 File Offset: 0x00025AD8
		internal object b(object A_1)
		{
			if (!(this.ValueMember != global::a.a("")) || this.d() == null)
			{
				return A_1;
			}
			PropertyDescriptorCollection itemProperties = this.d().GetItemProperties();
			PropertyDescriptor propertyDescriptor = itemProperties.Find(this.ValueMember, true);
			if (propertyDescriptor == null)
			{
				return null;
			}
			object obj = null;
			if (A_1 != null)
			{
				obj = propertyDescriptor.GetValue(A_1);
			}
			if (obj == DBNull.Value)
			{
				return null;
			}
			return obj;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00027940 File Offset: 0x00025B40
		private void h()
		{
			if (this.b != null)
			{
				if (this.c())
				{
					((IBindingList)this.d().List).ListChanged -= this.a;
				}
				this.d().ItemChanged -= this.a;
				this.d().PositionChanged -= this.a;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x000279AC File Offset: 0x00025BAC
		private void i()
		{
			if (this.b != null)
			{
				this.b = this.d().List;
				if (this.c())
				{
					((IBindingList)this.d().List).ListChanged += this.a;
				}
				this.d().ItemChanged += this.a;
				this.d().PositionChanged += this.a;
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00027A29 File Offset: 0x00025C29
		private void b(object A_1, EventArgs A_2)
		{
			this.a(null, new BindingMemberInfo(global::a.a("")), true);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00027A42 File Offset: 0x00025C42
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00027A4C File Offset: 0x00025C4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Browsable(false)]
		public UIComboBoxItem SelectedItem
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
					if (value == null)
					{
						if (this.f)
						{
							this.d = null;
							if (this.a)
							{
								base.Text = global::a.a("");
							}
						}
						base.a(null);
						base.a(-1);
						base.a(global::a.a(""));
					}
					else
					{
						this.d = value.Value;
						this.h = true;
						base.Text = value.Text;
						this.h = false;
						if (value.Image != null)
						{
							base.a(value.Image);
						}
						else
						{
							base.a(null);
							base.a(value.ImageIndex);
							base.a(value.ImageKey);
						}
					}
					this.f();
					if (this.a != null)
					{
						this.a.a(this.a);
					}
					if (this.b)
					{
						this.OnSelectedItemChanged(EventArgs.Empty);
						this.OnSelectedIndexChanged(EventArgs.Empty);
						this.OnSelectedValueChanged(EventArgs.Empty);
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00027B5F File Offset: 0x00025D5F
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00027B78 File Offset: 0x00025D78
		[DefaultValue(-1)]
		[Browsable(false)]
		public int SelectedIndex
		{
			get
			{
				if (this.a == null)
				{
					return -1;
				}
				return this.a.b;
			}
			set
			{
				if (this.SelectedIndex != value)
				{
					if (value >= this.Items.Count)
					{
						throw new IndexOutOfRangeException(global::a.a("ᒼᓙᓎᓌᓒᓏᓒᓎᓍᒉᓊᓛᓐᓞᓖᓎᓗᓝᒉᓠᓊᓜᒉᓘᓞᓝᒉᓘᓏᒉᓝᓑᓎᒉᓛᓊᓗᓐᓎᒉᓘᓏᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᓜ"));
					}
					if (value < 0)
					{
						this.SelectedItem = null;
						return;
					}
					UIComboBoxItem selectedItem = this.a(value);
					this.SelectedItem = selectedItem;
				}
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060007E6 RID: 2022 RVA: 0x00027BC7 File Offset: 0x00025DC7
		// (remove) Token: 0x060007E7 RID: 2023 RVA: 0x00027BE0 File Offset: 0x00025DE0
		[Description("Event fired when the SelectedItem property has changed.")]
		public event EventHandler SelectedItemChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00027BF9 File Offset: 0x00025DF9
		protected virtual void OnSelectedItemChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060007E9 RID: 2025 RVA: 0x00027C10 File Offset: 0x00025E10
		// (remove) Token: 0x060007EA RID: 2026 RVA: 0x00027C23 File Offset: 0x00025E23
		[Description("Event fired when the SelectedIndex property has changed.")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(UIComboBox.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIComboBox.c, value);
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00027C38 File Offset: 0x00025E38
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIComboBox.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060007EC RID: 2028 RVA: 0x00027C66 File Offset: 0x00025E66
		// (remove) Token: 0x060007ED RID: 2029 RVA: 0x00027C7F File Offset: 0x00025E7F
		[Description("Event fired when the SelectedValue property has changed.")]
		public event EventHandler SelectedValueChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00027C98 File Offset: 0x00025E98
		protected virtual void OnSelectedValueChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00027CAF File Offset: 0x00025EAF
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00027CB7 File Offset: 0x00025EB7
		[Description("Specifies whether the control should complete the typed text when there is a partial match in the list.")]
		[DefaultValue(true)]
		public bool AutoComplete
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00027CC0 File Offset: 0x00025EC0
		protected internal override void OnKeyPressed(EventArgs e)
		{
			base.OnKeyPressed(e);
			this.j();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00027CD0 File Offset: 0x00025ED0
		private void j()
		{
			if (this.Items.Count > 0 && this.g && this.Text.Length > 0)
			{
				string text = this.Text;
				UIComboBoxItem uicomboBoxItem = this.Items.a(text);
				if (uicomboBoxItem != null)
				{
					base.Text = uicomboBoxItem.Text;
					base.a(text.Length, uicomboBoxItem.Text.Length);
					if (base.DroppedDown)
					{
						this.a.a(uicomboBoxItem);
						this.a.l();
					}
				}
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00027D5C File Offset: 0x00025F5C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void InternalProcessChar(char keyChar)
		{
			if (char.IsLetterOrDigit(keyChar) && base.y() == EditStyle.DropDownList)
			{
				string a_ = keyChar.ToString();
				int a_2 = -1;
				if (this.a != null)
				{
					a_2 = this.Items.IndexOf(this.a);
				}
				UIComboBoxItem uicomboBoxItem = this.Items.a(a_2, a_);
				if (uicomboBoxItem != null)
				{
					this.SelectedItem = uicomboBoxItem;
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00027DB6 File Offset: 0x00025FB6
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x00027DC0 File Offset: 0x00025FC0
		[Bindable(BindableSupport.Yes)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public object SelectedValue
		{
			get
			{
				return this.d;
			}
			set
			{
				if (JNSBD.a(value, this.d, null, true) != 0)
				{
					this.d = value;
					if (this.d == null)
					{
						UIComboBoxItem uicomboBoxItem = this.a;
						base.Text = global::a.a("");
						this.a = uicomboBoxItem;
						if (this.SelectedItem == null)
						{
							this.OnSelectedValueChanged(EventArgs.Empty);
						}
						this.SelectedItem = null;
						return;
					}
					try
					{
						UIComboBoxItem uicomboBoxItem2 = this.Items[this.d];
						if (uicomboBoxItem2 != null)
						{
							this.SelectedItem = uicomboBoxItem2;
						}
						else if (uicomboBoxItem2 == this.SelectedItem)
						{
							this.OnSelectedValueChanged(EventArgs.Empty);
						}
						else
						{
							this.f = false;
							this.SelectedItem = null;
							this.f = true;
						}
						if (this.d != null && this.a == null)
						{
							this.h = true;
							base.Text = this.d.ToString();
							this.h = false;
						}
					}
					catch
					{
						this.SelectedItem = null;
					}
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00027EBC File Offset: 0x000260BC
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x00027EC4 File Offset: 0x000260C4
		[Localizable(true)]
		[Bindable(BindableSupport.Yes)]
		[DefaultValue("")]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value != this.Text)
				{
					this.h = true;
					base.Text = value;
					this.h = false;
					UIComboBoxItem uicomboBoxItem = this.Items[value];
					if (uicomboBoxItem != null)
					{
						if (uicomboBoxItem != this.SelectedItem)
						{
							this.a = false;
							this.SelectedItem = uicomboBoxItem;
							this.a = true;
							return;
						}
					}
					else
					{
						if (base.Text.Length > 0)
						{
							this.d = base.Text;
						}
						else
						{
							this.d = null;
						}
						this.OnSelectedValueChanged(EventArgs.Empty);
						this.f();
						if (this.a != null)
						{
							this.a = null;
							base.a(null);
							this.OnSelectedItemChanged(EventArgs.Empty);
							this.OnSelectedIndexChanged(EventArgs.Empty);
						}
					}
				}
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00027F88 File Offset: 0x00026188
		internal void c(object A_1)
		{
			this.i = true;
			this.d = A_1;
			if (this.d == null)
			{
				this.SelectedItem = null;
			}
			else
			{
				this.SelectedItem = this.Items[this.d];
			}
			if (this.a == null && A_1 != null)
			{
				base.Text = A_1.ToString();
			}
			this.i = false;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00027FE9 File Offset: 0x000261E9
		[Browsable(false)]
		public bool NotInList
		{
			get
			{
				return this.a == null;
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00027FF8 File Offset: 0x000261F8
		private new void b(int A_1)
		{
			int num;
			if (base.DroppedDown && this.a.k() != null)
			{
				num = this.Items.IndexOf(this.a.k()) + A_1;
			}
			else
			{
				num = this.SelectedIndex + A_1;
			}
			if (num >= this.Items.Count)
			{
				num = this.a.Count - 1;
			}
			UIComboBoxItem uicomboBoxItem = this.a(num);
			while (uicomboBoxItem != null && uicomboBoxItem.IsSeparator)
			{
				num++;
				uicomboBoxItem = this.a(num);
			}
			this.SelectedItem = uicomboBoxItem;
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.Focus, 0);
			}
			catch
			{
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000280A4 File Offset: 0x000262A4
		private void c(int A_1)
		{
			int num;
			if (base.DroppedDown && this.a.k() != null)
			{
				num = this.Items.IndexOf(this.a.k()) - A_1;
			}
			else
			{
				num = this.SelectedIndex - A_1;
			}
			if (num < 0)
			{
				num = 0;
			}
			UIComboBoxItem uicomboBoxItem = this.a(num);
			while (uicomboBoxItem != null && uicomboBoxItem.IsSeparator)
			{
				num--;
				uicomboBoxItem = this.a(num);
			}
			this.SelectedItem = uicomboBoxItem;
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.Focus, 0);
			}
			catch
			{
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0002813C File Offset: 0x0002633C
		protected internal override void OnDoMouseWheel(int delta)
		{
			if (base.DroppedDown && this.a != null)
			{
				this.a.a(delta);
				return;
			}
			if (!base.ReadOnly)
			{
				if (delta < 0)
				{
					this.b(1);
					return;
				}
				this.c(1);
			}
		}

		// Token: 0x0400020E RID: 526
		private new Container a;

		// Token: 0x0400020F RID: 527
		private new bool a = true;

		// Token: 0x04000210 RID: 528
		private new bool b = true;

		// Token: 0x04000211 RID: 529
		private new static readonly object a = new object();

		// Token: 0x04000212 RID: 530
		private new UIComboBoxItemCollection a;

		// Token: 0x04000213 RID: 531
		private bool c;

		// Token: 0x04000214 RID: 532
		private new object b;

		// Token: 0x04000215 RID: 533
		private bool d;

		// Token: 0x04000216 RID: 534
		private new BindingMemberInfo a;

		// Token: 0x04000217 RID: 535
		private new BindingMemberInfo b;

		// Token: 0x04000218 RID: 536
		private BindingMemberInfo c;

		// Token: 0x04000219 RID: 537
		private bool e;

		// Token: 0x0400021A RID: 538
		private new CurrencyManager a;

		// Token: 0x0400021B RID: 539
		private new IList a;

		// Token: 0x0400021C RID: 540
		private new CurrencyManager b;

		// Token: 0x0400021D RID: 541
		private new BindingContext a;

		// Token: 0x0400021E RID: 542
		private new IList b;

		// Token: 0x0400021F RID: 543
		private bool f = true;

		// Token: 0x04000220 RID: 544
		private new UIComboBoxItem a;

		// Token: 0x04000221 RID: 545
		private new EventHandler a;

		// Token: 0x04000222 RID: 546
		private static readonly object c = new object();

		// Token: 0x04000223 RID: 547
		private new EventHandler b;

		// Token: 0x04000224 RID: 548
		private bool g = true;

		// Token: 0x04000225 RID: 549
		private object d;

		// Token: 0x04000226 RID: 550
		private bool h;

		// Token: 0x04000227 RID: 551
		private bool i;
	}
}
