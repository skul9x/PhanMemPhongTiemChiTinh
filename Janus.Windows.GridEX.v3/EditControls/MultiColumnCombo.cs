using System;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200003E RID: 62
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[ToolboxItem(true)]
	[LookupBindingProperties("DataSource", "DisplayMember", "ValueMember", "Value")]
	[Designer(typeof(MultiColumnComboDesigner))]
	[DefaultProperty("DataSource")]
	[DefaultBindingProperty("Value")]
	public class MultiColumnCombo : ComboBase, JNSC, ISupportInitialize, IPersistComponentSettings
	{
		// Token: 0x06000B70 RID: 2928 RVA: 0x00056AD1 File Offset: 0x00054CD1
		public MultiColumnCombo()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.a();
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00056B10 File Offset: 0x00054D10
		protected override void Dispose(bool disposing)
		{
			if (this.SaveSettings)
			{
				this.SaveComponentSettings();
			}
			if (disposing && this.a != null)
			{
				this.a.SelectionChanged -= this.b;
				this.a.b(new EventHandler(this.a));
				this.a.Dispose();
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00056B80 File Offset: 0x00054D80
		private void a()
		{
			this.a = new GridEXDropDown();
			this.a.SelectionChanged += this.b;
			this.a.a(base.ControlStyle, false);
			this.a.a(new EventHandler(this.a));
			this.a.a = this;
			this.a.Visible = false;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00056BF0 File Offset: 0x00054DF0
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
			if (this.a != null)
			{
				this.a.BindingContext = this.BindingContext;
				this.e();
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00056C18 File Offset: 0x00054E18
		private void a(object A_1, EventArgs A_2)
		{
			this.e();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00056C20 File Offset: 0x00054E20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Represents the GridEXDropDown object associated to the control.")]
		public GridEXDropDown DropDownList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00056C28 File Offset: 0x00054E28
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x00056C5C File Offset: 0x00054E5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[Obsolete("'LayoutData' property is obsolete. To preserve GridEX settings use LoadLayoutFile method instead.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string LayoutData
		{
			get
			{
				PropertyValue root = new PropertyValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒵᓊᓢᓘᓞᓝ"), this.a);
				JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
				return janusLayoutWriter.ToString();
			}
			set
			{
				if (value != null && value != global::a.a(""))
				{
					try
					{
						JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(value);
						PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒵᓊᓢᓘᓞᓝ")];
						if (propertyValue != null)
						{
							propertyValue.DeserializeObject(this.a);
						}
					}
					catch
					{
						throw new InvalidOperationException(global::a.a("ᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒉᓜᓝᓛᓎᓊᓖᒉᓒᓜᒉᓒᓗᓟᓊᓕᓒᓍᒉᓘᓛᒉᓌᓘᓛᓛᓞᓙᓝᓎᓍᒗ"));
					}
				}
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00056CC8 File Offset: 0x00054EC8
		protected internal override void OnDropControl(bool mouseCapture)
		{
			if (this.a != null)
			{
				this.a.j();
			}
			this.a.h(false);
			base.OnDropControl(mouseCapture);
			if (this.a != null)
			{
				this.OnDropDown(EventArgs.Empty);
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
				clientRectangle.Height--;
				this.a.RightToLeft = this.RightToLeft;
				this.a.b(this.Value);
				this.a.f();
				this.a.a(clientRectangle, this);
				this.Cursor = Cursors.Arrow;
				JNSDI.a(this.a, mouseCapture);
			}
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00056D8C File Offset: 0x00054F8C
		private new void b(object A_1, EventArgs A_2)
		{
			if (!base.DroppedDown && this.SelectInDataSource)
			{
				this.a(this.a.e(), true);
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00056DB0 File Offset: 0x00054FB0
		protected override void OnHideDroppedControl(bool cancel)
		{
			this.a.b(cancel);
			this.a.h(this.SelectInDataSource);
			object a_ = this.a.e();
			this.OnDropDownHide(new ComboDropDownHideEventArgs(!cancel));
			if (!cancel)
			{
				if (base.EditControl != null)
				{
					JNSDI.a(base.EditControl);
				}
				this.a(a_, true);
				if (base.EditControl != null)
				{
					((JNSCR)base.EditControl).b(this.Text.Length, 0);
				}
			}
			this.Cursor = Cursors.Default;
			base.OnHideDroppedControl(cancel);
			this.OnCloseUp(EventArgs.Empty);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00056E54 File Offset: 0x00055054
		protected override void OnThemedAreasChanged(EventArgs e)
		{
			base.OnThemedAreasChanged(e);
			if (this.a != null)
			{
				if (base.ControlThemedAreas == ControlThemedAreas.All)
				{
					this.a.ThemedAreas = ThemedArea.All;
				}
				else
				{
					ThemedArea themedArea = ThemedArea.None;
					if (base.a(ControlThemedAreas.Border))
					{
						themedArea = ThemedArea.ControlBorder;
					}
					if (base.a(ControlThemedAreas.Button))
					{
						themedArea |= ThemedArea.EditControls;
					}
					this.a.ThemedAreas = themedArea;
				}
				this.a.VisualStyle = base.VisualStyle;
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00056EC4 File Offset: 0x000550C4
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (base.DroppedDown)
			{
				JNSDI.a(this.a, true);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00056EE4 File Offset: 0x000550E4
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			if (base.DroppedDown)
			{
				Point mousePosition = Control.MousePosition;
				if (this.a.Bounds.Contains(mousePosition.X, mousePosition.Y))
				{
					JNSDI.a(this.a, true);
				}
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00056F38 File Offset: 0x00055138
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (base.EditControl != null && !((JNSCR)base.EditControl).k)
			{
				if (this.a != null)
				{
					if (!this.b)
					{
						if (this.Text.Length == 0)
						{
							this.a(null, true);
							return;
						}
						if (this.a.d(this.Text))
						{
							this.a(this.a.c(this.Text), true);
							return;
						}
						if (this.Text.Length > 0)
						{
							this.a = this.Text;
							this.OnValueChanged(EventArgs.Empty);
							return;
						}
						if (this.a != null)
						{
							this.a = null;
							this.OnValueChanged(EventArgs.Empty);
							return;
						}
					}
				}
				else
				{
					this.a(this.Text, true);
				}
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00057014 File Offset: 0x00055214
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Return && this.f())
			{
				return true;
			}
			if (base.DroppedDown && this.a != null && this.DataSource != null && this.a.a(keyData))
			{
				return true;
			}
			switch (keyData)
			{
			case Keys.Left:
			case Keys.Right:
				return true;
			case Keys.Up:
				this.b();
				return true;
			case Keys.Down:
				this.c();
				return true;
			default:
				return base.ProcessDialogKey(keyData);
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00057090 File Offset: 0x00055290
		private new void b()
		{
			if (this.DataSource == null || base.ReadOnly)
			{
				return;
			}
			this.a.b(this.Value);
			this.a.MovePrevious();
			try
			{
				this.a(this.a.e(), true);
				if (base.EditControl != null)
				{
					base.EditControl.SelectAll();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00057104 File Offset: 0x00055304
		private void c()
		{
			if (this.DataSource == null || base.ReadOnly)
			{
				return;
			}
			this.a.b(this.Value);
			this.a.MoveNext();
			try
			{
				this.a(this.a.e(), true);
				if (base.EditControl != null)
				{
					base.EditControl.SelectAll();
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00057178 File Offset: 0x00055378
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00057180 File Offset: 0x00055380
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

		// Token: 0x06000B84 RID: 2948 RVA: 0x00057189 File Offset: 0x00055389
		protected internal override void OnKeyPressed()
		{
			base.OnKeyPressed();
			this.d();
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00057198 File Offset: 0x00055398
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (this.a != null && base.ComboStyle == ComboStyle.DropDownList && !base.ReadOnly && char.IsLetterOrDigit(e.KeyChar))
			{
				string a_ = e.KeyChar.ToString(JNSDI.a());
				object obj = this.a.b(this.Value, a_);
				if (obj != null)
				{
					this.a(obj, true);
				}
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00057204 File Offset: 0x00055404
		private void d()
		{
			if (this.a != null && this.Text.Length > 0)
			{
				if (this.a)
				{
					string text = this.Text;
					this.a.SelectionChanged -= this.b;
					object obj = this.a.e(text);
					this.a.SelectionChanged += this.b;
					if (obj != null)
					{
						this.a(obj, true);
						this.b = true;
						this.Text = text + this.Text.Substring(text.Length);
						this.b = false;
						((JNSCR)base.EditControl).b(this.Text.Length, text.Length);
						return;
					}
					this.a = text;
					this.OnValueChanged(EventArgs.Empty);
					return;
				}
				else
				{
					this.Value = this.a.c(this.Text);
				}
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x000572FC File Offset: 0x000554FC
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00057304 File Offset: 0x00055504
		[Bindable(BindableSupport.Yes)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a(value, false);
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00057310 File Offset: 0x00055510
		private void a(object A_1, bool A_2)
		{
			if (JNSDI.a(A_1, this.a, null, false) == 0)
			{
				this.a = A_1;
				this.e();
				return;
			}
			this.a = A_1;
			this.e();
			this.OnValueChanged(EventArgs.Empty);
			if (A_2)
			{
				base.Modified = true;
				return;
			}
			base.Modified = false;
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06000B8A RID: 2954 RVA: 0x00057365 File Offset: 0x00055565
		// (remove) Token: 0x06000B8B RID: 2955 RVA: 0x00057378 File Offset: 0x00055578
		[Description("Event fired when the Value property has changed")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(MultiColumnCombo.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(MultiColumnCombo.b, value);
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0005738C File Offset: 0x0005558C
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[MultiColumnCombo.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000573BC File Offset: 0x000555BC
		private void e()
		{
			bool flag = this.b;
			this.b = true;
			try
			{
				if (this.a != null && this.a.ReplaceValues)
				{
					this.Text = this.a.a(this.a, global::a.a(""));
					if (this.a.ImageColumn != null)
					{
						base.Image = this.a.a(this.a);
					}
					this.a.f();
				}
				else if (JNSDI.a(this.a))
				{
					this.Text = global::a.a("");
				}
				else
				{
					this.Text = JNSDI.a(this.a);
				}
			}
			catch
			{
			}
			finally
			{
				if (this.c && this.a != null && this.a.e() != null)
				{
					object obj = this.a.FindItem(this.a);
					if (obj != null)
					{
						GridEXRow row = this.a.GetRow(obj);
						if (row != null)
						{
							this.DropDownList.e().Position = row.RowIndex;
						}
					}
				}
				this.b = flag;
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000574F4 File Offset: 0x000556F4
		private bool f()
		{
			if (base.DroppedDown)
			{
				if (this.a != null)
				{
					this.a.b(false);
					return true;
				}
				base.DroppedDown = false;
			}
			else if (this.a && base.EditControl != null)
			{
				if (base.EditControl.SelectionLength > 0 && base.EditControl.SelectionLength == base.EditControl.Text.Length)
				{
					base.EditControl.SelectionStart = this.Text.Length;
				}
				else if (base.EditControl.SelectionLength > 0)
				{
					base.EditControl.SelectAll();
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00057597 File Offset: 0x00055797
		[Browsable(false)]
		public bool NotInList
		{
			get
			{
				return base.ComboStyle != ComboStyle.DropDownList && this.Text.Length > 0 && !this.a.d(this.Text);
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000575C6 File Offset: 0x000557C6
		void JNSC.OnDropListHide(bool cancel)
		{
			this.OnHideDroppedControl(cancel);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000575CF File Offset: 0x000557CF
		void JNSC.OnComputeRows()
		{
			if (this.a != null)
			{
				this.e();
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x000575DF File Offset: 0x000557DF
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x000575EC File Offset: 0x000557EC
		[Description("The name of a list in a data source for which the drop down list displays its data.")]
		[Category("Data")]
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design", typeof(UITypeEditor))]
		[DefaultValue("")]
		public string DataMember
		{
			get
			{
				return this.a.DataMember;
			}
			set
			{
				this.a.DataMember = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x000575FA File Offset: 0x000557FA
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x00057602 File Offset: 0x00055802
		[DefaultValue(false)]
		[Description("Specifies whether a change in the value of the control changes the position in the CurrencyManager the control is bound to.")]
		public bool SelectInDataSource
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
					this.a.h(value);
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00057620 File Offset: 0x00055820
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x0005762D File Offset: 0x0005582D
		[Description("The source of data for the MultiColumnCombo control.")]
		[Category("Data")]
		[AttributeProvider(typeof(IListSource))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[DefaultValue(null)]
		public object DataSource
		{
			get
			{
				return this.DropDownList.DataSource;
			}
			set
			{
				this.DropDownList.SetDataBinding(value, this.DataMember);
				this.e();
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00057647 File Offset: 0x00055847
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00057654 File Offset: 0x00055854
		[Description("Specifies the property of the data source whose contents you want to display.")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[DefaultValue("")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		public string DisplayMember
		{
			get
			{
				return this.a.DisplayMember;
			}
			set
			{
				this.a.DisplayMember = value;
				this.e();
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00057668 File Offset: 0x00055868
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.a.SetDataBinding(dataSource, dataMember);
			this.e();
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0005767D File Offset: 0x0005587D
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x0005768A File Offset: 0x0005588A
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[DefaultValue("")]
		[Description("Specifies the property of the data source from which to draw the value.")]
		public string ValueMember
		{
			get
			{
				return this.a.ValueMember;
			}
			set
			{
				this.a.ValueMember = value;
				this.e();
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0005769E File Offset: 0x0005589E
		protected override void OnImageListChanged(EventArgs e)
		{
			base.OnImageListChanged(e);
			this.a.ImageList = base.ImageList;
			this.e();
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000576BE File Offset: 0x000558BE
		public override void Refresh()
		{
			this.a.Refresh();
			this.e();
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06000B9F RID: 2975 RVA: 0x000576D1 File Offset: 0x000558D1
		// (remove) Token: 0x06000BA0 RID: 2976 RVA: 0x000576EA File Offset: 0x000558EA
		[Description("Event fired when the drop down list is shown")]
		public event EventHandler DropDown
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

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00057703 File Offset: 0x00055903
		protected virtual void OnDropDown(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06000BA2 RID: 2978 RVA: 0x0005771A File Offset: 0x0005591A
		// (remove) Token: 0x06000BA3 RID: 2979 RVA: 0x00057733 File Offset: 0x00055933
		[Description("Event fired when the drop down list is closed")]
		public event EventHandler CloseUp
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

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0005774C File Offset: 0x0005594C
		protected virtual void OnCloseUp(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06000BA5 RID: 2981 RVA: 0x00057763 File Offset: 0x00055963
		// (remove) Token: 0x06000BA6 RID: 2982 RVA: 0x0005777C File Offset: 0x0005597C
		[Description("Event fired when the drop down list is hidden")]
		public event ComboDropDownHideEventHandler DropDownHide
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (ComboDropDownHideEventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (ComboDropDownHideEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00057795 File Offset: 0x00055995
		protected virtual void OnDropDownHide(ComboDropDownHideEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000577AC File Offset: 0x000559AC
		protected override void OnLostFocus(EventArgs e)
		{
			if (!base.ContainsFocus)
			{
				base.OnLostFocus(e);
				base.DroppedDown = false;
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000577C4 File Offset: 0x000559C4
		protected override void OnLeave(EventArgs e)
		{
			this.e();
			base.OnLeave(e);
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x000577D4 File Offset: 0x000559D4
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x00057802 File Offset: 0x00055A02
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public GridEXLayout DesignTimeLayout
		{
			get
			{
				if (this.a != null)
				{
					GridEXLayout gridEXLayout = this.a.a();
					if (gridEXLayout != null)
					{
						gridEXLayout.a = this;
					}
					return gridEXLayout;
				}
				return null;
			}
			set
			{
				if (this.a != null)
				{
					this.a.b(value);
				}
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00057818 File Offset: 0x00055A18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDesignTimeLayout()
		{
			return this.a != null && this.a.ShouldSerializeDesignTimeLayout();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0005782F File Offset: 0x00055A2F
		protected internal override void OnDoMouseWheel(int delta)
		{
			base.OnDoMouseWheel(delta);
			if (base.DroppedDown)
			{
				if (this.a != null)
				{
					this.a.a(delta);
					return;
				}
			}
			else
			{
				if (delta < 0)
				{
					this.c();
					return;
				}
				this.b();
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00057866 File Offset: 0x00055A66
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0005786F File Offset: 0x00055A6F
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00057884 File Offset: 0x00055A84
		[Browsable(false)]
		public object SelectedItem
		{
			get
			{
				return this.a.FindItem(this.a);
			}
			set
			{
				GridEXRow row = this.a.GetRow(value);
				if (row != null)
				{
					object dataRow = row.DataRow;
					object obj = this.a.c(dataRow);
					if (obj != null)
					{
						this.Value = obj;
					}
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000578C0 File Offset: 0x00055AC0
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x000578F0 File Offset: 0x00055AF0
		public int SelectedIndex
		{
			get
			{
				object selectedItem = this.SelectedItem;
				if (selectedItem != null)
				{
					GridEXRow row = this.a.GetRow(selectedItem);
					if (row != null)
					{
						return row.Position;
					}
				}
				return -1;
			}
			set
			{
				if (value == -1)
				{
					this.Value = null;
					return;
				}
				GridEXRow row = this.a.GetRow(value);
				if (row != null)
				{
					object dataRow = row.DataRow;
					object obj = this.a.c(dataRow);
					if (obj != null)
					{
						this.Value = obj;
					}
				}
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00057937 File Offset: 0x00055B37
		protected override void OnColorSchemeChanged()
		{
			base.OnColorSchemeChanged();
			if (this.a != null)
			{
				this.a.VisualStyleManager = base.VisualStyleManager;
				this.a.ColorScheme = base.ColorScheme;
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00057969 File Offset: 0x00055B69
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a != null)
			{
				this.a.Font = this.Font;
			}
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0005798B File Offset: 0x00055B8B
		void ISupportInitialize.BeginInit()
		{
			((ISupportInitialize)this.a).BeginInit();
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00057998 File Offset: 0x00055B98
		void ISupportInitialize.EndInit()
		{
			((ISupportInitialize)this.a).EndInit();
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000579A8 File Offset: 0x00055BA8
		private JanusApplicationSettings g()
		{
			if (this.a == null)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			else if (this.a.SettingsKey != this.SettingsKey)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			return this.a;
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00057A04 File Offset: 0x00055C04
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			byte[] layoutSettings = this.g().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream = new MemoryStream(layoutSettings);
				this.a.LoadLayoutFile(memoryStream);
				memoryStream.Close();
				memoryStream.Dispose();
			}
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00057A50 File Offset: 0x00055C50
		public void ResetComponentSettings()
		{
			this.g().Reset();
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00057A60 File Offset: 0x00055C60
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.a.SaveLayoutFile(memoryStream);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			this.g().LayoutSettings = memoryStream.ToArray();
			this.g().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00057AB7 File Offset: 0x00055CB7
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00057ABF File Offset: 0x00055CBF
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00057AC8 File Offset: 0x00055CC8
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00057AF2 File Offset: 0x00055CF2
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if (string.IsNullOrEmpty(this.a) && base.Name.Length > 0)
				{
					return base.Name;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000443 RID: 1091
		private new GridEXDropDown a;

		// Token: 0x04000444 RID: 1092
		private new bool a = true;

		// Token: 0x04000445 RID: 1093
		private new bool b;

		// Token: 0x04000446 RID: 1094
		private new object a;

		// Token: 0x04000447 RID: 1095
		private new static readonly object b = new object();

		// Token: 0x04000448 RID: 1096
		private bool c;

		// Token: 0x04000449 RID: 1097
		private new EventHandler a;

		// Token: 0x0400044A RID: 1098
		private new EventHandler b;

		// Token: 0x0400044B RID: 1099
		private new ComboDropDownHideEventHandler a;

		// Token: 0x0400044C RID: 1100
		private new JanusApplicationSettings a;

		// Token: 0x0400044D RID: 1101
		private bool d;

		// Token: 0x0400044E RID: 1102
		private new string a = global::a.a("");
	}
}
