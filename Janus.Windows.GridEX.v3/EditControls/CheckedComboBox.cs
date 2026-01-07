using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200005F RID: 95
	[Designer(typeof(CheckedComboBoxDesigner))]
	[ToolboxItem(true)]
	[DefaultProperty("DataSource")]
	[DefaultEvent("CheckedValuesChanged")]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[LookupBindingProperties("DropDownDataSource", "DropDownDisplayMember", "DropDownValueMember", "Values")]
	public class CheckedComboBox : ComboBase, JNSC, IPersistComponentSettings
	{
		// Token: 0x06000F42 RID: 3906 RVA: 0x00067138 File Offset: 0x00065338
		public CheckedComboBox()
		{
			base.b();
			this.a();
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0006715C File Offset: 0x0006535C
		protected override void Dispose(bool disposing)
		{
			if (this.SaveSettings)
			{
				this.SaveComponentSettings();
			}
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.a));
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.a(null);
					this.a.Dispose();
					this.a = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x000671D8 File Offset: 0x000653D8
		[Description("Represents the GridEXDropDown object associated to the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public GridEXDropDown DropDownList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000671E0 File Offset: 0x000653E0
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000671E9 File Offset: 0x000653E9
		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			this.e();
			if (this.a != null)
			{
				this.a.BindingContext = this.BindingContext;
				this.a(true);
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00067218 File Offset: 0x00065418
		private void a()
		{
			this.a = new List<CheckedComboBox.a>();
			this.a = new GridEXDropDown();
			this.a.a = this;
			this.a.a = this;
			this.a.a(new EventHandler(this.a));
			this.a.ImageList = base.ImageList;
			this.a = new JNSED(this.a, null);
			this.a.a(this);
			this.a.a(base.ControlStyle);
			this.a.a(base.ControlStyle, true);
			this.a = CheckedComboUpdateMode.Automatic;
			this.a = string.Empty;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x000672D0 File Offset: 0x000654D0
		protected internal override void OnDropControl(bool mouseCapture)
		{
			base.OnDropControl(mouseCapture);
			if (this.a != null)
			{
				this.OnDropDown(EventArgs.Empty);
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
				clientRectangle.Height--;
				this.a.RightToLeft = this.RightToLeft;
				this.a.a = base.FindForm();
				this.a.a(clientRectangle);
				this.a.a(this.CheckedValues);
				this.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0006736C File Offset: 0x0006556C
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

		// Token: 0x06000F4A RID: 3914 RVA: 0x000673DC File Offset: 0x000655DC
		protected override void OnImageListChanged(EventArgs e)
		{
			base.OnImageListChanged(e);
			this.a.ImageList = base.ImageList;
			this.a(false);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x000673FD File Offset: 0x000655FD
		private void a(object A_1, EventArgs A_2)
		{
			this.a(true);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00067408 File Offset: 0x00065608
		private void a(bool A_1)
		{
			this.a = true;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.a.Count; i++)
			{
				if (A_1)
				{
					this.a[i] = this.a(this.a[i].a);
				}
				string value = global::a.a("");
				value = this.a[i].a;
				stringBuilder.Append(value);
				if (i < this.a.Count - 1)
				{
					stringBuilder.Append(global::a.a("ᒕᒉ"));
				}
			}
			this.Text = stringBuilder.ToString();
			base.SelectAll();
			this.a = false;
			base.Invalidate();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000674C3 File Offset: 0x000656C3
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.b();
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000674D4 File Offset: 0x000656D4
		private new void b()
		{
			if (!this.a)
			{
				string[] array = this.Text.Split(new string[]
				{
					global::a.a("ᒕ")
				}, StringSplitOptions.RemoveEmptyEntries);
				this.a.Clear();
				foreach (string text in array)
				{
					string a_ = text.Trim();
					object a_2 = this.a.c(a_);
					this.a.Add(this.a(a_2));
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0006755C File Offset: 0x0006575C
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x0006758A File Offset: 0x0006578A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x000675A0 File Offset: 0x000657A0
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x000675AD File Offset: 0x000657AD
		[DefaultValue(true)]
		public bool DropDownButtonsVisible
		{
			get
			{
				return this.a.b();
			}
			set
			{
				this.a.a(value);
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000675BB File Offset: 0x000657BB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDesignTimeLayout()
		{
			return this.a != null && this.a.ShouldSerializeDesignTimeLayout();
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x000675D2 File Offset: 0x000657D2
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x000675DF File Offset: 0x000657DF
		[AttributeProvider(typeof(IListSource))]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Category("DropDown DataBinding")]
		[Description("The source of data for the dropdown list.")]
		public object DropDownDataSource
		{
			get
			{
				return this.a.DataSource;
			}
			set
			{
				this.a.DataSource = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x000675ED File Offset: 0x000657ED
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x000675FA File Offset: 0x000657FA
		[Description("The name of a list in a data source for which the drop down list displays its data.")]
		[DefaultValue("")]
		[Editor(typeof(JNSX), typeof(UITypeEditor))]
		[Category("DropDown DataBinding")]
		public string DropDownDataMember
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

		// Token: 0x06000F58 RID: 3928 RVA: 0x00067608 File Offset: 0x00065808
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.a.SetDataBinding(dataSource, dataMember);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00067618 File Offset: 0x00065818
		public void RetrieveStructure()
		{
			this.a.RetrieveStructure();
			GridEXColumn gridEXColumn = new GridEXColumn();
			gridEXColumn.Width = 24;
			gridEXColumn.ActAsSelector = true;
			gridEXColumn.UseHeaderSelector = false;
			gridEXColumn.Key = base.Name + global::a.a("ᓈᒼᓎᓕᓎᓌᓝᓘᓛ");
			this.a.Columns.Insert(0, gridEXColumn);
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00067679 File Offset: 0x00065879
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x0006768B File Offset: 0x0006588B
		protected override bool UseHighlightColorCore
		{
			get
			{
				return base.DroppedDown || base.UseHighlightColorCore;
			}
			set
			{
				base.UseHighlightColorCore = value;
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00067694 File Offset: 0x00065894
		protected override void PaintText(Graphics g, Brush foreBrush, Rectangle textRect)
		{
			if (base.ComboStyle == ComboStyle.DropDownList)
			{
				JNSAD.a(g, textRect, this.CheckedValues, this.a, base.ImageList, this.Font, foreBrush, base.i(), this.RightToLeft == RightToLeft.Yes);
				return;
			}
			base.PaintText(g, foreBrush, textRect);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000676E4 File Offset: 0x000658E4
		protected override void OnHideDroppedControl(bool cancel)
		{
			this.OnDropDownHide(new ComboDropDownHideEventArgs(!cancel));
			if (!cancel)
			{
				this.CheckedValues = this.a.i();
			}
			this.Cursor = Cursors.Default;
			base.OnHideDroppedControl(cancel);
			if (!base.DroppedDown)
			{
				JNSDI.a(this);
			}
			this.OnCloseUp(EventArgs.Empty);
		}

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06000F5E RID: 3934 RVA: 0x0006773F File Offset: 0x0006593F
		// (remove) Token: 0x06000F5F RID: 3935 RVA: 0x00067758 File Offset: 0x00065958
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

		// Token: 0x06000F60 RID: 3936 RVA: 0x00067771 File Offset: 0x00065971
		protected virtual void OnDropDown(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06000F61 RID: 3937 RVA: 0x00067788 File Offset: 0x00065988
		// (remove) Token: 0x06000F62 RID: 3938 RVA: 0x000677A1 File Offset: 0x000659A1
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

		// Token: 0x06000F63 RID: 3939 RVA: 0x000677BA File Offset: 0x000659BA
		protected virtual void OnCloseUp(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06000F64 RID: 3940 RVA: 0x000677D1 File Offset: 0x000659D1
		// (remove) Token: 0x06000F65 RID: 3941 RVA: 0x000677EA File Offset: 0x000659EA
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

		// Token: 0x06000F66 RID: 3942 RVA: 0x00067803 File Offset: 0x00065A03
		protected virtual void OnDropDownHide(ComboDropDownHideEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x0006781A File Offset: 0x00065A1A
		void JNSC.OnDropListHide(bool cancel)
		{
			this.OnHideDroppedControl(cancel);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00067823 File Offset: 0x00065A23
		void JNSC.OnComputeRows()
		{
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00067828 File Offset: 0x00065A28
		private static bool a(object A_0, object A_1)
		{
			if (A_0 == null && A_1 == null)
			{
				return false;
			}
			if (!(A_0 is IList) || !(A_1 is IList))
			{
				return true;
			}
			IList list = (IList)A_0;
			IList list2 = (IList)A_1;
			if (list.Count != list2.Count)
			{
				return true;
			}
			foreach (object value in list)
			{
				if (!list2.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x000678C0 File Offset: 0x00065AC0
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x00067918 File Offset: 0x00065B18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object[] CheckedValues
		{
			get
			{
				if (this.a.Count == 0)
				{
					return null;
				}
				object[] array = new object[this.a.Count];
				for (int i = 0; i < this.a.Count; i++)
				{
					array[i] = this.a[i].a;
				}
				return array;
			}
			set
			{
				if (CheckedComboBox.a(this.CheckedValues, value))
				{
					this.a.Clear();
					if (value != null)
					{
						for (int i = 0; i < value.Length; i++)
						{
							object a_ = value[i];
							this.a.Add(this.a(a_));
						}
					}
					this.a(false);
					this.OnCheckedValuesChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0006797C File Offset: 0x00065B7C
		private CheckedComboBox.a a(object A_1)
		{
			CheckedComboBox.a a = new CheckedComboBox.a();
			a.a = A_1;
			if (this.a.FindItem(A_1) == null)
			{
				a.a = string.Concat(A_1);
				a.a = true;
			}
			else
			{
				a.a = false;
				if (this.a.ReplaceValues)
				{
					a.a = this.a.a(A_1, global::a.a(""));
				}
				else
				{
					a.a = string.Concat(A_1);
				}
			}
			return a;
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x000679FC File Offset: 0x00065BFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public object[] NotInListItems
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this.a.Count; i++)
				{
					if (this.a[i].a)
					{
						arrayList.Add(this.a[i].a);
					}
				}
				if (arrayList.Count == 0)
				{
					return null;
				}
				object[] array = new object[arrayList.Count];
				arrayList.CopyTo(array);
				return null;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00067A70 File Offset: 0x00065C70
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x00067AD4 File Offset: 0x00065CD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object[] CheckedItems
		{
			get
			{
				if (this.a.Count == 0)
				{
					return null;
				}
				object[] array = new object[this.a.Count];
				for (int i = 0; i < this.a.Count; i++)
				{
					array[i] = this.a.FindItem(this.a[i].a);
				}
				return array;
			}
			set
			{
				if (value != null)
				{
					object[] array = new object[value.Length];
					for (int i = 0; i < value.Length; i++)
					{
						object obj = this.a.c(value[i]);
						array[i] = obj;
					}
					this.CheckedValues = array;
					return;
				}
				this.CheckedValues = null;
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00067B1D File Offset: 0x00065D1D
		protected override void OnValidating(CancelEventArgs e)
		{
			if (this.a == CheckedComboUpdateMode.Automatic)
			{
				e.Cancel = !this.UpdateValueDataSource();
			}
			if (!e.Cancel)
			{
				base.OnValidating(e);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00067B45 File Offset: 0x00065D45
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00067B52 File Offset: 0x00065D52
		[Category("DropDown DataBinding")]
		[DefaultValue("")]
		public string DropDownValueMember
		{
			get
			{
				return this.a.ValueMember;
			}
			set
			{
				this.a.ValueMember = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00067B60 File Offset: 0x00065D60
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x00067B6D File Offset: 0x00065D6D
		[Category("DropDown DataBinding")]
		[DefaultValue("")]
		public string DropDownDisplayMember
		{
			get
			{
				return this.a.DisplayMember;
			}
			set
			{
				this.a.DisplayMember = value;
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00067B7C File Offset: 0x00065D7C
		private void c()
		{
			if (this.a == null)
			{
				this.CheckedValues = null;
				return;
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a)
			{
				if (this.a != null && this.a.Length > 0)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
					if (properties != null)
					{
						PropertyDescriptor propertyDescriptor = properties.Find(this.a, true);
						if (propertyDescriptor != null)
						{
							arrayList.Add(propertyDescriptor.GetValue(obj));
							continue;
						}
					}
				}
				arrayList.Add(obj);
			}
			object[] array = new object[arrayList.Count];
			arrayList.CopyTo(array);
			this.CheckedValues = array;
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00067C4C File Offset: 0x00065E4C
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x00067C54 File Offset: 0x00065E54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[Browsable(false)]
		public IList Values
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					this.a = null;
					this.CheckedValues = null;
				}
				else
				{
					if (value == null)
					{
						throw new ArgumentException(global::a.a("ᒫᓒᓗᓍᓊᓋᓕᓎᒿᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓝᓑᓊᓝᒉᓒᓖᓙᓕᓎᓖᓎᓗᓝᓜᒉᒲᒵᓒᓜᓝ"));
					}
					this.a = value;
				}
				this.c();
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00067C8B File Offset: 0x00065E8B
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x00067C93 File Offset: 0x00065E93
		[Bindable(BindableSupport.No)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x00067C9C File Offset: 0x00065E9C
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x00067CA4 File Offset: 0x00065EA4
		[DefaultValue("")]
		public string ValueItemDataMember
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
					this.c();
				}
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00067CC1 File Offset: 0x00065EC1
		private new object b(object A_1)
		{
			return null;
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00067CC4 File Offset: 0x00065EC4
		public bool UpdateValueDataSource()
		{
			if (this.a != null)
			{
				bool flag = false;
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					if (this.a[i].a)
					{
						CheckedBoxNotInListEventArs checkedBoxNotInListEventArs = new CheckedBoxNotInListEventArs(this.a[i].a);
						this.OnNotInList(checkedBoxNotInListEventArs);
						switch (checkedBoxNotInListEventArs.Action)
						{
						case NotInListAction.Discard:
							this.a.RemoveAt(i);
							break;
						case NotInListAction.Continue:
							flag = true;
							break;
						case NotInListAction.Cancel:
							return false;
						}
					}
				}
				if (flag)
				{
					this.a(true);
				}
				IList list;
				if (this.CheckedValues == null)
				{
					list = new ArrayList();
				}
				else
				{
					list = this.CheckedValues;
				}
				bool[] array = new bool[list.Count];
				for (int j = 0; j < list.Count; j++)
				{
					array[j] = false;
				}
				IList list2 = this.a;
				PropertyDescriptor propertyDescriptor = null;
				try
				{
					for (int k = list2.Count - 1; k >= 0; k--)
					{
						object obj = list2[k];
						object value = obj;
						if (propertyDescriptor == null && this.a != null && this.a.Length > 0)
						{
							PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
							if (properties != null)
							{
								propertyDescriptor = properties.Find(this.a, true);
							}
						}
						if (propertyDescriptor != null)
						{
							value = propertyDescriptor.GetValue(obj);
						}
						int num = list.IndexOf(value);
						if (num == -1)
						{
							list2.RemoveAt(k);
						}
						else
						{
							array[num] = true;
						}
					}
					for (int l = 0; l < array.Length; l++)
					{
						if (!array[l])
						{
							object obj2 = this.b(list[l]);
							if (obj2 != null)
							{
								if (!list2.Contains(obj2))
								{
									list2.Add(obj2);
								}
							}
							else if (list2 is IBindingList)
							{
								obj2 = ((IBindingList)list2).AddNew();
								if (propertyDescriptor == null && this.a != null && this.a.Length > 0)
								{
									PropertyDescriptorCollection properties2 = TypeDescriptor.GetProperties(obj2);
									if (properties2 != null)
									{
										propertyDescriptor = properties2.Find(this.a, true);
									}
								}
								if (propertyDescriptor != null)
								{
									propertyDescriptor.SetValue(obj2, list[l]);
								}
								if (obj2 is IEditableObject)
								{
									((IEditableObject)obj2).EndEdit();
								}
							}
							else
							{
								list2.Add(list[l]);
							}
						}
					}
				}
				catch (Exception a_)
				{
					this.a(a_);
					return false;
				}
			}
			this.a(false);
			base.Invalidate();
			return true;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00067F58 File Offset: 0x00066158
		private void a(Exception A_1)
		{
			MessageBox.Show(A_1.Message);
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06000F7F RID: 3967 RVA: 0x00067F66 File Offset: 0x00066166
		// (remove) Token: 0x06000F80 RID: 3968 RVA: 0x00067F7F File Offset: 0x0006617F
		public event CheckedBoxNotInListEventHandler NotInList
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (CheckedBoxNotInListEventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (CheckedBoxNotInListEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00067F98 File Offset: 0x00066198
		protected virtual void OnNotInList(CheckedBoxNotInListEventArs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06000F82 RID: 3970 RVA: 0x00067FAF File Offset: 0x000661AF
		// (remove) Token: 0x06000F83 RID: 3971 RVA: 0x00067FC8 File Offset: 0x000661C8
		public event EventHandler CheckedValuesChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.c = (EventHandler)Delegate.Combine(this.c, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.c = (EventHandler)Delegate.Remove(this.c, value);
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00067FE1 File Offset: 0x000661E1
		protected virtual void OnCheckedValuesChanged(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00067FF8 File Offset: 0x000661F8
		protected override void OnColorSchemeChanged()
		{
			base.OnColorSchemeChanged();
			if (this.a != null)
			{
				this.a.VisualStyleManager = base.VisualStyleManager;
				this.a.ColorScheme = base.ColorScheme;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0006802A File Offset: 0x0006622A
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x00068037 File Offset: 0x00066237
		[Localizable(true)]
		[DefaultValue("OK")]
		public string ButtonOKText
		{
			get
			{
				return this.a.a;
			}
			set
			{
				this.a.a = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00068045 File Offset: 0x00066245
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x00068052 File Offset: 0x00066252
		[Localizable(true)]
		[DefaultValue("Cancel")]
		public string ButtonCancelText
		{
			get
			{
				return this.a.b;
			}
			set
			{
				this.a.b = value;
			}
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00068060 File Offset: 0x00066260
		public void CheckAll()
		{
			this.a.CheckAllRecords();
			this.CheckedValues = this.a.i();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0006807E File Offset: 0x0006627E
		public void UncheckAll()
		{
			this.CheckedValues = null;
			if (this.a != null)
			{
				this.a.UnCheckAllRecords();
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0006809A File Offset: 0x0006629A
		private CurrencyManager d()
		{
			return this.a;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000680A4 File Offset: 0x000662A4
		private void a(CurrencyManager A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.ItemChanged -= this.a;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.Values = this.a.List;
					this.a.ItemChanged += this.a;
					return;
				}
				this.Values = null;
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00068118 File Offset: 0x00066318
		private void a(object A_1, ItemChangedEventArgs A_2)
		{
			this.Values = this.a.List;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0006812C File Offset: 0x0006632C
		private void e()
		{
			if (base.IsHandleCreated)
			{
				CurrencyManager a_ = null;
				if (this.a != null)
				{
					try
					{
						a_ = (this.BindingContext[this.a, this.b] as CurrencyManager);
					}
					catch
					{
						this.ValuesDataMember = global::a.a("");
						return;
					}
				}
				this.a(a_);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00068194 File Offset: 0x00066394
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x0006819C File Offset: 0x0006639C
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[DefaultValue(null)]
		[AttributeProvider(typeof(IListSource))]
		public object ValuesDataSource
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a is IComponent)
					{
						((IComponent)this.a).Disposed -= this.b;
					}
					this.a = value;
					this.e();
					if (this.a is IComponent)
					{
						((IComponent)this.a).Disposed += this.b;
					}
				}
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00068211 File Offset: 0x00066411
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x00068219 File Offset: 0x00066419
		[DefaultValue("")]
		[Editor(typeof(JNSX), typeof(UITypeEditor))]
		public string ValuesDataMember
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.e();
				}
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00068236 File Offset: 0x00066436
		private new void b(object A_1, EventArgs A_2)
		{
			this.b = global::a.a("");
			this.ValuesDataSource = null;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0006824F File Offset: 0x0006644F
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a != null)
			{
				this.a.Font = this.Font;
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00068274 File Offset: 0x00066474
		private JanusApplicationSettings f()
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

		// Token: 0x06000F97 RID: 3991 RVA: 0x000682D0 File Offset: 0x000664D0
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			byte[] layoutSettings = this.f().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream = new MemoryStream(layoutSettings);
				this.a.LoadLayoutFile(memoryStream);
				memoryStream.Close();
				memoryStream.Dispose();
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0006831C File Offset: 0x0006651C
		public void ResetComponentSettings()
		{
			this.f().Reset();
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0006832C File Offset: 0x0006652C
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.a.SaveLayoutFile(memoryStream);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			this.f().LayoutSettings = memoryStream.ToArray();
			this.f().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00068383 File Offset: 0x00066583
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0006838B File Offset: 0x0006658B
		[DefaultValue(true)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00068394 File Offset: 0x00066594
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x000683BE File Offset: 0x000665BE
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if (string.IsNullOrEmpty(this.c) && base.Name.Length > 0)
				{
					return base.Name;
				}
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x04000537 RID: 1335
		private new List<CheckedComboBox.a> a;

		// Token: 0x04000538 RID: 1336
		private new CheckedComboUpdateMode a;

		// Token: 0x04000539 RID: 1337
		private new GridEXDropDown a;

		// Token: 0x0400053A RID: 1338
		private new JNSED a;

		// Token: 0x0400053B RID: 1339
		private new bool a;

		// Token: 0x0400053C RID: 1340
		private new EventHandler a;

		// Token: 0x0400053D RID: 1341
		private new EventHandler b;

		// Token: 0x0400053E RID: 1342
		private new ComboDropDownHideEventHandler a;

		// Token: 0x0400053F RID: 1343
		private new IList a;

		// Token: 0x04000540 RID: 1344
		private new string a;

		// Token: 0x04000541 RID: 1345
		private new CheckedBoxNotInListEventHandler a;

		// Token: 0x04000542 RID: 1346
		private EventHandler c;

		// Token: 0x04000543 RID: 1347
		private new object a;

		// Token: 0x04000544 RID: 1348
		private new string b;

		// Token: 0x04000545 RID: 1349
		private new CurrencyManager a;

		// Token: 0x04000546 RID: 1350
		private new JanusApplicationSettings a;

		// Token: 0x04000547 RID: 1351
		private new bool b;

		// Token: 0x04000548 RID: 1352
		private string c = global::a.a("");

		// Token: 0x0200019B RID: 411
		private new class a
		{
			// Token: 0x06001BDF RID: 7135 RVA: 0x000A6EA0 File Offset: 0x000A50A0
			internal a()
			{
			}

			// Token: 0x04000BC8 RID: 3016
			internal object a;

			// Token: 0x04000BC9 RID: 3017
			internal string a;

			// Token: 0x04000BCA RID: 3018
			internal bool a;
		}
	}
}
