using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000027 RID: 39
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(true)]
	public class UIFontPicker : UIComboBase
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x0002818C File Offset: 0x0002638C
		public UIFontPicker()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.a();
			this.a.Font = new Font(this.Font.FontFamily, 12f, this.Font.Style);
			this.g();
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00028220 File Offset: 0x00026420
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0002823F File Offset: 0x0002643F
		private new void a()
		{
			this.a = new Container();
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002824C File Offset: 0x0002644C
		internal new UIComboBoxItemCollection b()
		{
			if (this.a == null)
			{
				this.a = new UIComboBoxItemCollection(this);
				this.a.a(this.a);
			}
			return this.a;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00028279 File Offset: 0x00026479
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x000282A4 File Offset: 0x000264A4
		[Localizable(true)]
		[Description("Represents the Font used by the drop down window")]
		public new Font DropListFont
		{
			get
			{
				if (this.a == null)
				{
					this.a = new Font(this.Font.FontFamily, 10f);
				}
				return this.a;
			}
			set
			{
				this.a = value;
				this.a = false;
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000282B4 File Offset: 0x000264B4
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a)
			{
				this.ResetDropListFont();
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000282CB File Offset: 0x000264CB
		public new bool ShouldSerializeDropListFont()
		{
			return !this.a;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000282D6 File Offset: 0x000264D6
		public new void ResetDropListFont()
		{
			if (this.a && this.a != null)
			{
				this.a = null;
			}
			this.a = true;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000282F8 File Offset: 0x000264F8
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
				this.a.RightToLeft = this.RightToLeft;
				this.a.a(base.ImageList);
				this.a.b(base.FlatBorderColor);
				this.a.b(base.SelectedItemFormatStyle);
				this.a.a(base.ItemsFormatStyle);
				this.a.a(this.e());
				this.a.ForeColor = this.a.ForeColor;
				this.a.c(base.ControlAppearance.WindowColor);
				this.a.a = base.H();
				this.a.a(base.MaxDropDownItems);
				this.a.b(base.MaxDropDownWidth);
				this.a.Font = this.DropListFont;
				this.a.b(this.UseFontInFontNames);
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

		// Token: 0x06000808 RID: 2056 RVA: 0x000284B0 File Offset: 0x000266B0
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled)
			{
				this.InternalProcessChar(e.KeyChar);
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000284D0 File Offset: 0x000266D0
		protected internal override void OnDropHide(bool cancel)
		{
			this.a.c(cancel);
			if (!cancel)
			{
				this.e = true;
				this.a(this.a.k());
				this.e = false;
				if (this.a != null && this.a)
				{
					base.a(0, this.Text.Length);
					JNSBD.a(this.a);
				}
			}
			else if (this.a == null)
			{
				this.Text = global::a.a("");
				base.a(null);
			}
			else
			{
				this.Text = this.a.Text;
				base.a(this.a.a(base.ImageList));
			}
			base.OnDropHide(cancel);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0002858C File Offset: 0x0002678C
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

		// Token: 0x0600080B RID: 2059 RVA: 0x000285CC File Offset: 0x000267CC
		internal new bool c()
		{
			return this.b;
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x000285D4 File Offset: 0x000267D4
		internal new void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000285DD File Offset: 0x000267DD
		protected internal override void OnKeyPressed(EventArgs e)
		{
			base.OnKeyPressed(e);
			this.d();
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000285EC File Offset: 0x000267EC
		private void d()
		{
			if (this.b().Count > 0 && this.b && this.Text.Length > 0)
			{
				string text = this.Text;
				UIComboBoxItem uicomboBoxItem = this.b().a(text);
				if (uicomboBoxItem != null)
				{
					this.Text = uicomboBoxItem.Text;
					base.a(text.Length, uicomboBoxItem.Text.Length);
					if (base.DroppedDown)
					{
						this.a.a(uicomboBoxItem);
					}
				}
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002866C File Offset: 0x0002686C
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (!this.c)
			{
				UIComboBoxItem uicomboBoxItem;
				if (this.Text.Length == 0)
				{
					uicomboBoxItem = null;
				}
				else
				{
					uicomboBoxItem = this.b()[this.Text];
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
				if (!this.h)
				{
					this.OnChange(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000286F6 File Offset: 0x000268F6
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00028700 File Offset: 0x00026900
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
					this.c = true;
					base.Text = value;
					this.c = false;
					UIComboBoxItem uicomboBoxItem = this.b()[value];
					if (value == null || value.Length <= 0)
					{
						uicomboBoxItem = null;
					}
					if (uicomboBoxItem != null)
					{
						if (uicomboBoxItem != this.e())
						{
							this.d = false;
							this.a(uicomboBoxItem);
							this.d = true;
							return;
						}
					}
					else
					{
						if (base.Text.Length > 0)
						{
							this.a = base.Text;
						}
						else
						{
							this.a = null;
						}
						this.OnSelectedValueChanged(EventArgs.Empty);
						if (this.a != null)
						{
							this.a = null;
							base.a(null);
						}
					}
				}
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000287B4 File Offset: 0x000269B4
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Prior:
			case Keys.Next:
				break;
			default:
				switch (keyData)
				{
				case Keys.Up:
				case Keys.Down:
					return true;
				}
				return base.IsInputKey(keyData);
			}
			return true;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000287F4 File Offset: 0x000269F4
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
				if (this.a == null)
				{
					this.c(8);
				}
				else
				{
					this.c(7);
				}
				e.Handled = true;
				break;
			case Keys.Next:
				if (this.a == null)
				{
					this.b(8);
				}
				else
				{
					this.b(7);
				}
				e.Handled = true;
				return;
			case Keys.End:
			case Keys.Home:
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

		// Token: 0x06000814 RID: 2068 RVA: 0x000288D7 File Offset: 0x00026AD7
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return (base.DroppedDown && this.a != null && this.a.DropedProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00028900 File Offset: 0x00026B00
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00028908 File Offset: 0x00026B08
		[Bindable(BindableSupport.Yes)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object SelectedValue
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.Equals(this.a))
				{
					return;
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a == null)
					{
						UIComboBoxItem uicomboBoxItem = this.a;
						base.Text = global::a.a("");
						this.a = uicomboBoxItem;
						this.a(null);
					}
					else
					{
						this.a(this.b()[this.a]);
					}
					this.OnSelectedValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00028988 File Offset: 0x00026B88
		internal new UIComboBoxItem e()
		{
			return this.a;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00028990 File Offset: 0x00026B90
		internal new void a(UIComboBoxItem A_1)
		{
			if (this.a != A_1 || this.e)
			{
				this.a = A_1;
				if (this.a != null && this.f)
				{
					this.b(this.a.a);
					UIComboBoxItem uicomboBoxItem = this.a(this.a.a);
					if (uicomboBoxItem != null)
					{
						this.a = uicomboBoxItem;
					}
				}
				if (this.a == null)
				{
					base.Text = global::a.a("");
					this.SelectedValue = null;
					base.a(null);
				}
				else
				{
					this.c = true;
					this.SelectedValue = this.a.Value;
					base.Text = this.a.Text;
					base.a(this.a.a(base.ImageList));
					this.c = false;
				}
				if (this.a != null)
				{
					this.a.a(this.a);
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00028A83 File Offset: 0x00026C83
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00028A8B File Offset: 0x00026C8B
		[DefaultValue(true)]
		[Description("Specifying whether the font names are displayed using their corresponding Font.")]
		[Localizable(true)]
		public bool UseFontInFontNames
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00028AA3 File Offset: 0x00026CA3
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00028AC0 File Offset: 0x00026CC0
		[DefaultValue(-1)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int SelectedIndex
		{
			get
			{
				if (this.a == null)
				{
					return -1;
				}
				return this.b().IndexOf(this.a);
			}
			set
			{
				if (this.SelectedIndex != value)
				{
					if (value >= this.b().Count)
					{
						throw new IndexOutOfRangeException(global::a.a("ᒼᓙᓎᓌᓒᓏᓒᓎᓍᒉᓊᓛᓐᓞᓖᓎᓗᓝᒉᓠᓊᓜᒉᓘᓞᓝᒉᓘᓏᒉᓝᓑᓎᒉᓛᓊᓗᓐᓎᒉᓘᓏᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᓜ"));
					}
					UIComboBoxItem a_ = this.a(value);
					this.a(a_);
				}
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0600081D RID: 2077 RVA: 0x00028B03 File Offset: 0x00026D03
		// (remove) Token: 0x0600081E RID: 2078 RVA: 0x00028B1C File Offset: 0x00026D1C
		[Description("Event fired when the SelectedValue property has changed.")]
		public event EventHandler SelectedValueChanged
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

		// Token: 0x0600081F RID: 2079 RVA: 0x00028B35 File Offset: 0x00026D35
		protected virtual void OnSelectedValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00028B4C File Offset: 0x00026D4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void InternalProcessChar(char keyChar)
		{
			if (char.IsLetterOrDigit(keyChar) && base.y() == EditStyle.DropDownList)
			{
				string a_ = keyChar.ToString();
				int a_2 = -1;
				if (this.a != null)
				{
					a_2 = this.b().IndexOf(this.a);
				}
				UIComboBoxItem uicomboBoxItem = this.b().a(a_2, a_);
				if (uicomboBoxItem != null)
				{
					this.a(uicomboBoxItem);
				}
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00028BA8 File Offset: 0x00026DA8
		private new UIComboBoxItem a(FontFamily A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			int num = 0;
			if (this.a != null && this.a.Length > 0)
			{
				num = this.a.Length - 1;
			}
			for (int i = num; i < this.a.Count; i++)
			{
				UIComboBoxItem uicomboBoxItem = this.a[i];
				if (!uicomboBoxItem.a && string.Compare(uicomboBoxItem.a.Name, A_1.Name, true, invariantCulture) == 0)
				{
					return uicomboBoxItem;
				}
			}
			return null;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00028C24 File Offset: 0x00026E24
		private new UIComboBoxItem a(int A_1)
		{
			foreach (object obj in this.b())
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				if (uicomboBoxItem.b == A_1)
				{
					return uicomboBoxItem;
				}
			}
			return null;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00028C88 File Offset: 0x00026E88
		internal new void a(object A_1)
		{
			this.h = true;
			this.a = A_1;
			if (this.a == null)
			{
				this.a(null);
			}
			else
			{
				this.a(this.b()[this.a]);
			}
			if (this.a == null && A_1 != null)
			{
				this.Text = A_1.ToString();
			}
			this.h = false;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00028CEC File Offset: 0x00026EEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal override void OnAcceptChanges(EventArgs e)
		{
			if (!base.DroppedDown)
			{
				if (this.b && this.a != null)
				{
					this.a.SelectionStart = this.Text.Length;
				}
				this.f();
				return;
			}
			if (this.a != null)
			{
				this.a.c(false);
				return;
			}
			base.DroppedDown = false;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00028D4C File Offset: 0x00026F4C
		protected internal override void OnCancelChanges(EventArgs e)
		{
			if (this.SelectedValue != null)
			{
				UIComboBoxItem a_ = this.b()[this.SelectedValue];
				this.a(a_);
				return;
			}
			this.a(null);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00028D84 File Offset: 0x00026F84
		private void f()
		{
			UIComboBoxItem uicomboBoxItem;
			if (this.Text.Length == 0)
			{
				uicomboBoxItem = null;
			}
			else
			{
				uicomboBoxItem = this.b()[this.Text];
			}
			if (uicomboBoxItem != null)
			{
				this.SelectedValue = uicomboBoxItem.Value;
				base.Invalidate();
				return;
			}
			if (this.SelectedValue != null)
			{
				UIComboBoxItem a_ = this.b()[this.SelectedValue];
				this.a(a_);
				return;
			}
			this.a(null);
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00028DF3 File Offset: 0x00026FF3
		[Browsable(false)]
		public bool NotInList
		{
			get
			{
				return this.e() == null;
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00028E00 File Offset: 0x00027000
		private new void b(int A_1)
		{
			int num;
			if (base.DroppedDown && this.a.k() != null)
			{
				num = this.b().IndexOf(this.a.k()) + A_1;
			}
			else
			{
				num = this.SelectedIndex + A_1;
			}
			if (num == this.b)
			{
				num++;
			}
			if (num >= this.b().Count)
			{
				num = 0;
			}
			UIComboBoxItem uicomboBoxItem = this.a(num);
			if (uicomboBoxItem == null)
			{
				this.Text = global::a.a("");
				base.a(null);
				if (this.a != null)
				{
					this.a.a(null);
				}
			}
			else
			{
				this.Text = uicomboBoxItem.Text;
				base.a(uicomboBoxItem.a(base.ImageList));
				if (this.a != null)
				{
					this.a.a(uicomboBoxItem);
				}
			}
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.Focus, 0);
			}
			catch
			{
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00028EF0 File Offset: 0x000270F0
		private void c(int A_1)
		{
			int num;
			if (base.DroppedDown && this.a.k() != null)
			{
				num = this.b().IndexOf(this.a.k()) - A_1;
			}
			else
			{
				num = this.SelectedIndex - A_1;
			}
			if (num == this.b)
			{
				num--;
			}
			if (num < 0)
			{
				num = this.b().Count - 1;
			}
			UIComboBoxItem uicomboBoxItem = this.a(num);
			if (uicomboBoxItem == null)
			{
				this.Text = global::a.a("");
				base.a(null);
				if (this.a != null)
				{
					this.a.a(null);
				}
			}
			else
			{
				this.Text = uicomboBoxItem.Text;
				base.a(uicomboBoxItem.a(base.ImageList));
				if (this.a != null)
				{
					this.a.a(uicomboBoxItem);
				}
			}
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.Focus, 0);
			}
			catch
			{
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00028FE0 File Offset: 0x000271E0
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

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x0002901A File Offset: 0x0002721A
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00029036 File Offset: 0x00027236
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public FontFamily[] RecentItems
		{
			get
			{
				if (this.a == null)
				{
					this.a = new FontFamily[0];
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.g();
				}
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x0002904E File Offset: 0x0002724E
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x00029056 File Offset: 0x00027256
		[Description("Represents the maximum number of recent items that will be displayed on top of the list.")]
		[DefaultValue(10)]
		[Localizable(true)]
		public int MaxRecentItems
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
					this.g();
				}
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00029070 File Offset: 0x00027270
		private void b(FontFamily A_1)
		{
			int num = this.RecentItems.Length + 1;
			foreach (FontFamily fontFamily in this.RecentItems)
			{
				if (fontFamily != null && fontFamily.Equals(A_1))
				{
					num--;
				}
			}
			if (num > this.a)
			{
				num = this.a;
			}
			FontFamily[] array = new FontFamily[num];
			if (num > 0)
			{
				array.SetValue(A_1, 0);
				int num2 = 1;
				for (int j = 0; j < this.RecentItems.Length; j++)
				{
					FontFamily fontFamily2 = (FontFamily)this.RecentItems.GetValue(j);
					if (fontFamily2 == null || !fontFamily2.Equals(A_1))
					{
						array.SetValue(fontFamily2, num2);
						num2++;
						if (num2 >= this.a)
						{
							break;
						}
					}
				}
			}
			this.RecentItems = array;
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00029134 File Offset: 0x00027334
		public void SetFamilies(FontFamily[] families)
		{
			this.b = families;
			this.a = null;
			this.g();
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002914A File Offset: 0x0002734A
		protected internal override void OnVisualStyleChanged()
		{
			base.OnVisualStyleChanged();
			this.g();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00029158 File Offset: 0x00027358
		private new void g()
		{
			int lcid = CultureInfo.CurrentCulture.LCID;
			this.b().Clear();
			this.b = -1;
			Image image;
			if (base.VisualStyle != VisualStyle.Office2007)
			{
				image = JNSBD.a(JNSAC.D());
			}
			else
			{
				image = JNSBD.a(JNSAC.G());
			}
			if (base.D() != null && this.e() != null)
			{
				base.a(image);
			}
			if (this.RecentItems.Length > 0)
			{
				UIComboBoxItem uicomboBoxItem;
				foreach (FontFamily fontFamily in this.RecentItems)
				{
					uicomboBoxItem = new UIComboBoxItem(fontFamily, 0);
					uicomboBoxItem.Image = image;
					uicomboBoxItem.Text = fontFamily.GetName(lcid);
					uicomboBoxItem.a = fontFamily;
					this.b().a(uicomboBoxItem);
				}
				uicomboBoxItem = new UIComboBoxItem(null);
				uicomboBoxItem.a = true;
				this.b().a(uicomboBoxItem);
				this.b = uicomboBoxItem.b;
			}
			FontFamily[] families;
			if (this.b == null)
			{
				families = FontFamily.Families;
			}
			else
			{
				families = this.b;
			}
			foreach (FontFamily fontFamily2 in families)
			{
				UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(fontFamily2, 0);
				uicomboBoxItem.Image = image;
				uicomboBoxItem.Text = fontFamily2.GetName(lcid);
				uicomboBoxItem.a = fontFamily2;
				this.b().a(uicomboBoxItem);
			}
			if (this.e() == null)
			{
				this.a(this.a(this.Font.FontFamily));
			}
		}

		// Token: 0x04000228 RID: 552
		private new Container a;

		// Token: 0x04000229 RID: 553
		private new UIComboBoxItemCollection a;

		// Token: 0x0400022A RID: 554
		private new bool a = true;

		// Token: 0x0400022B RID: 555
		private new Font a;

		// Token: 0x0400022C RID: 556
		private new bool b = true;

		// Token: 0x0400022D RID: 557
		private bool c;

		// Token: 0x0400022E RID: 558
		private bool d = true;

		// Token: 0x0400022F RID: 559
		private new object a;

		// Token: 0x04000230 RID: 560
		private bool e;

		// Token: 0x04000231 RID: 561
		private bool f = true;

		// Token: 0x04000232 RID: 562
		private new UIComboBoxItem a;

		// Token: 0x04000233 RID: 563
		private bool g = true;

		// Token: 0x04000234 RID: 564
		private new EventHandler a;

		// Token: 0x04000235 RID: 565
		private bool h;

		// Token: 0x04000236 RID: 566
		private new FontFamily[] a;

		// Token: 0x04000237 RID: 567
		private new int a = 10;

		// Token: 0x04000238 RID: 568
		private new FontFamily[] b;

		// Token: 0x04000239 RID: 569
		private new int b = -1;
	}
}
