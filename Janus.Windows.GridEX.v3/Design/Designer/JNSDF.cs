using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;
using Microsoft.Win32;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200005D RID: 93
	[ToolboxItem(false)]
	internal class JNSDF : UserControl, JNSI
	{
		// Token: 0x06000ED8 RID: 3800 RVA: 0x00063A44 File Offset: 0x00061C44
		public JNSDF()
		{
			this.P();
			this.a.CommandsVisibleIfAvailable = false;
			this.a.BindingContext = new BindingContext();
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06000ED9 RID: 3801 RVA: 0x00063A76 File Offset: 0x00061C76
		// (remove) Token: 0x06000EDA RID: 3802 RVA: 0x00063A8F File Offset: 0x00061C8F
		public event EventHandler DataChanged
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

		// Token: 0x06000EDB RID: 3803 RVA: 0x00063AA8 File Offset: 0x00061CA8
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00063ABF File Offset: 0x00061CBF
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00063ADE File Offset: 0x00061CDE
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x00063AE6 File Offset: 0x00061CE6
		object JNSI.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && !(value is ICollection))
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = (ICollection)value;
					this.a();
				}
			}
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00063B14 File Offset: 0x00061D14
		private void a()
		{
			if (this.a == null)
			{
				this.a = JNSDF.CollectionType.None;
			}
			else if (this.a is GridEXColumnCollection)
			{
				this.a = JNSDF.CollectionType.Columns;
			}
			else if (this.a is GridEXColumnSetCollection)
			{
				this.a = JNSDF.CollectionType.ColumnSets;
			}
			else if (this.a is GridEXChildTableCollection)
			{
				this.a = JNSDF.CollectionType.ChildTables;
			}
			else if (this.a is GridEXFormatConditionCollection)
			{
				this.a = JNSDF.CollectionType.FormatConditions;
			}
			else if (this.a is GridEXFormatStyleCollection)
			{
				this.a = JNSDF.CollectionType.FormatStyles;
			}
			else if (this.a is GridEXSortKeyCollection)
			{
				this.a = JNSDF.CollectionType.SortKeys;
			}
			else if (this.a is GridEXGroupCollection)
			{
				this.a = JNSDF.CollectionType.Groups;
			}
			else if (this.a is GridEXDropDownCollection)
			{
				this.a = JNSDF.CollectionType.DropDowns;
			}
			else if (this.a is GridEXGroupHeaderTotalCollection)
			{
				this.a = JNSDF.CollectionType.GroupHeaderTotals;
			}
			else if (this.a is GridEXStoredFilterCollection)
			{
				this.a = JNSDF.CollectionType.StoredFilters;
			}
			else if (this.a is GridEXCustomGroupCollection)
			{
				this.a = JNSDF.CollectionType.CustomGroups;
			}
			else if (this.a is GridEXCustomGroupRowCollection)
			{
				this.a = JNSDF.CollectionType.CustomGroupRows;
			}
			if (this.a == JNSDF.CollectionType.Columns)
			{
				if (((GridEXColumnCollection)this.a).GridEX is GridEXDropDown)
				{
					this.h.Visible = false;
				}
				else
				{
					this.h.Visible = true;
				}
				this.j.Visible = true;
			}
			else
			{
				this.j.Visible = false;
				this.h.Visible = false;
			}
			if (this.b())
			{
				this.a.PropertySort = PropertySort.CategorizedAlphabetical;
				this.j.Pushed = true;
			}
			else
			{
				this.a.PropertySort = PropertySort.Alphabetical;
				this.j.Pushed = false;
			}
			this.i.Visible = (this.a == JNSDF.CollectionType.ColumnSets);
			if (this.a != null)
			{
				this.a = new ArrayList(this.a.Count);
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object value = enumerator.Current;
						this.a.Add(value);
					}
					goto IL_244;
				}
			}
			this.a = new ArrayList();
			IL_244:
			this.c();
			if (this.a.Items.Count > 0)
			{
				this.a.SelectedIndex = 0;
			}
			this.w();
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00063DA0 File Offset: 0x00061FA0
		private bool b()
		{
			if (this.a == JNSDF.CollectionType.Columns)
			{
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"));
					string text = (string)registryKey.GetValue(global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒬᓘᓕᓞᓖᓗᓜ"), global::a.a("ᒽᒻᒾᒮ"));
					registryKey.Close();
					if (text == global::a.a("ᒽᒻᒾᒮ"))
					{
						return true;
					}
					return false;
				}
				catch
				{
					return true;
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00063E24 File Offset: 0x00062024
		private void a(bool A_1)
		{
			if (this.a == JNSDF.CollectionType.Columns)
			{
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"));
					string value;
					if (A_1)
					{
						value = global::a.a("ᒽᒻᒾᒮ");
					}
					else
					{
						value = global::a.a("ᒯᒪᒵᒼᒮ");
					}
					registryKey.SetValue(global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒬᓘᓕᓞᓖᓗᓜ"), value);
					registryKey.Close();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00063E98 File Offset: 0x00062098
		private void c()
		{
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Items.Add(new GridEXValueListItem(this.a[i], this.a(i, this.a[i])));
			}
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00063F18 File Offset: 0x00062118
		private string a(int A_1, object A_2)
		{
			GridEXCustomGroupRow gridEXCustomGroupRow = A_2 as GridEXCustomGroupRow;
			if (gridEXCustomGroupRow != null)
			{
				if (gridEXCustomGroupRow.GroupCaption.Length == 0)
				{
					return string.Concat(new object[]
					{
						global::a.a("ᓄ"),
						A_1,
						global::a.a("ᓆᒉᒖᒉᓤ"),
						gridEXCustomGroupRow.GetType().Name,
						global::a.a("ᓦ")
					});
				}
				return string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					gridEXCustomGroupRow.GroupCaption,
					global::a.a("ᒐ")
				});
			}
			else
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_2).Find(global::a.a("ᒴᓎᓢ"), true);
				string text = global::a.a("");
				if (propertyDescriptor != null)
				{
					text = (string)propertyDescriptor.GetValue(A_2);
				}
				if (text.Length > 0)
				{
					return string.Concat(new object[]
					{
						global::a.a("ᓄ"),
						A_1,
						global::a.a("ᓆᒉᒖᒉᒐ"),
						text,
						global::a.a("ᒐ")
					});
				}
				return string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1,
					global::a.a("ᓆᒉᒖᒉᓤ"),
					A_2.GetType().Name,
					global::a.a("ᓦ")
				});
			}
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000640B0 File Offset: 0x000622B0
		bool JNSI.CommitChanges()
		{
			switch (this.a)
			{
			case JNSDF.CollectionType.Columns:
				return this.t();
			case JNSDF.CollectionType.ColumnSets:
				return this.v();
			case JNSDF.CollectionType.FormatConditions:
				return this.f();
			case JNSDF.CollectionType.FormatStyles:
				return this.u();
			case JNSDF.CollectionType.Groups:
				return this.k();
			case JNSDF.CollectionType.SortKeys:
				return this.h();
			case JNSDF.CollectionType.ChildTables:
				return this.d();
			case JNSDF.CollectionType.DropDowns:
				return this.s();
			case JNSDF.CollectionType.GroupHeaderTotals:
				return this.l();
			case JNSDF.CollectionType.StoredFilters:
				return this.r();
			case JNSDF.CollectionType.CustomGroups:
				return this.o();
			case JNSDF.CollectionType.CustomGroupRows:
				return this.p();
			default:
				return true;
			}
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00064153 File Offset: 0x00062353
		void JNSI.SetSite(ISite site)
		{
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00064155 File Offset: 0x00062355
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x00064160 File Offset: 0x00062360
		Image JNSI.ItemImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				int num = (int)this.a.Font.GetHeight() + 2;
				if (this.a != null && this.a.Height + 2 > num)
				{
					num = this.a.Height + 2;
				}
				this.a.ItemHeight = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000641C8 File Offset: 0x000623C8
		private bool d()
		{
			GridEXChildTableCollection gridEXChildTableCollection = (GridEXChildTableCollection)this.a;
			((ISupportInitialize)gridEXChildTableCollection.GridEX).BeginInit();
			gridEXChildTableCollection.Clear();
			foreach (object obj in this.a)
			{
				GridEXTable table = (GridEXTable)obj;
				gridEXChildTableCollection.Add(table);
			}
			((ISupportInitialize)gridEXChildTableCollection.GridEX).EndInit();
			return true;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0006424C File Offset: 0x0006244C
		private bool e()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)this.a[i];
				if (!gridEXFormatCondition.a(((GridEXFormatConditionCollection)this.a).a))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓘᓛᒉᓖᓘᓛᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᑶᒬᓘᓕᓞᓖᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x000642C8 File Offset: 0x000624C8
		private bool f()
		{
			if (!this.e())
			{
				return false;
			}
			GridEXFormatConditionCollection gridEXFormatConditionCollection = (GridEXFormatConditionCollection)this.a;
			((ISupportInitialize)gridEXFormatConditionCollection.a()).BeginInit();
			gridEXFormatConditionCollection.Clear();
			GridEXFormatCondition[] array = new GridEXFormatCondition[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXFormatCondition gridEXFormatCondition in array)
			{
				gridEXFormatCondition.a(null);
			}
			gridEXFormatConditionCollection.AddRange(array);
			((ISupportInitialize)gridEXFormatConditionCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0006434C File Offset: 0x0006254C
		private bool g()
		{
			GridEXTable a_ = ((GridEXSortKeyCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXSortKey gridEXSortKey = (GridEXSortKey)this.a[i];
				if (!gridEXSortKey.a(a_))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓘᓛᒉᓖᓘᓛᓎᒉᒼᓘᓛᓝᒴᓎᓢᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᑶᒬᓘᓕᓞᓖᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓘᓋᓓᓎᓌᓝᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000643C8 File Offset: 0x000625C8
		private bool h()
		{
			if (!this.g())
			{
				return false;
			}
			GridEXSortKeyCollection gridEXSortKeyCollection = (GridEXSortKeyCollection)this.a;
			((ISupportInitialize)gridEXSortKeyCollection.a()).BeginInit();
			gridEXSortKeyCollection.Clear();
			GridEXSortKey[] array = new GridEXSortKey[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXSortKey gridEXSortKey in array)
			{
				gridEXSortKey.a(null);
			}
			gridEXSortKeyCollection.AddRange(array);
			((ISupportInitialize)gridEXSortKeyCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0006444C File Offset: 0x0006264C
		private bool i()
		{
			GridEXTable a_ = ((GridEXGroupCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXGroup gridEXGroup = (GridEXGroup)this.a[i];
				if (!gridEXGroup.a(a_))
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(global::a.a("ᒸᓗᓎᒉᓘᓛᒉᓖᓘᓛᓎᒉᒰᓛᓘᓞᓙᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓟᓊᓕᓒᓍᒗᑳᑶᒬᓘᓕᓞᓖᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓘᓋᓓᓎᓌᓝᒉᓝᓘᒉᓋᓎᒉᓟᓊᓕᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000644C8 File Offset: 0x000626C8
		private bool j()
		{
			GridEXTable table = ((GridEXGroupHeaderTotalCollection)this.a).Table;
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXGroupHeaderTotal gridEXGroupHeaderTotal = (GridEXGroupHeaderTotal)this.a[i];
				try
				{
					gridEXGroupHeaderTotal.a(table);
				}
				catch (Exception ex)
				{
					this.a.SelectedIndex = i;
					MessageBox.Show(ex.Message, this.a(i, gridEXGroupHeaderTotal), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00064554 File Offset: 0x00062754
		private bool k()
		{
			if (!this.i())
			{
				return false;
			}
			GridEXGroupCollection gridEXGroupCollection = (GridEXGroupCollection)this.a;
			((ISupportInitialize)gridEXGroupCollection.a()).BeginInit();
			gridEXGroupCollection.Clear();
			GridEXGroup[] array = new GridEXGroup[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXGroup gridEXGroup in array)
			{
				gridEXGroup.a = null;
			}
			gridEXGroupCollection.AddRange(array);
			((ISupportInitialize)gridEXGroupCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000645D8 File Offset: 0x000627D8
		private bool l()
		{
			if (!this.j())
			{
				return false;
			}
			GridEXGroupHeaderTotalCollection gridEXGroupHeaderTotalCollection = (GridEXGroupHeaderTotalCollection)this.a;
			((ISupportInitialize)gridEXGroupHeaderTotalCollection.Table.GridEX).BeginInit();
			gridEXGroupHeaderTotalCollection.Clear();
			GridEXGroupHeaderTotal[] array = new GridEXGroupHeaderTotal[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXGroupHeaderTotal gridEXGroupHeaderTotal in array)
			{
				gridEXGroupHeaderTotal.a = null;
			}
			gridEXGroupHeaderTotalCollection.AddRange(array);
			((ISupportInitialize)gridEXGroupHeaderTotalCollection.Table.GridEX).EndInit();
			return true;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00064668 File Offset: 0x00062868
		private bool m()
		{
			GridEXTable table = ((GridEXCustomGroupCollection)this.a).Table;
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXCustomGroup gridEXCustomGroup = (GridEXCustomGroup)this.a[i];
				if (gridEXCustomGroup.CustomGroupType == CustomGroupType.CompositeColumns)
				{
					if (gridEXCustomGroup.CompositeColumns == null)
					{
						MessageBox.Show(global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒉᓊᓛᓎᒉᓗᓘᓝᒉᓍᓎᓏᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓐᓛᓘᓞᓙ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						this.a.SelectedIndex = i;
						return false;
					}
					foreach (GridEXColumn gridEXColumn in gridEXCustomGroup.CompositeColumns)
					{
						if (!table.CanGroupBy(gridEXColumn))
						{
							MessageBox.Show(global::a.a("ᒬᓘᓕᓞᓖᓗᒉᒐ") + this.a(gridEXColumn.Index, gridEXColumn) + global::a.a("ᒐᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᓐᓛᓘᓞᓙᒉᓊᒉᓝᓑᓒᓜᒉᓝᓊᓋᓕᓎᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00064760 File Offset: 0x00062960
		private bool n()
		{
			GridEXTable a_ = ((GridEXCustomGroupRowCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXCustomGroupRow gridEXCustomGroupRow = (GridEXCustomGroupRow)this.a[i];
				if (gridEXCustomGroupRow.Condition != null)
				{
					try
					{
						gridEXCustomGroupRow.Condition.a(a_);
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message, global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						this.a.SelectedIndex = i;
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x000647FC File Offset: 0x000629FC
		private bool o()
		{
			if (!this.m())
			{
				return false;
			}
			GridEXCustomGroupCollection gridEXCustomGroupCollection = (GridEXCustomGroupCollection)this.a;
			gridEXCustomGroupCollection.Clear();
			foreach (object obj in this.a)
			{
				GridEXCustomGroup gridEXCustomGroup = (GridEXCustomGroup)obj;
				gridEXCustomGroup.a = null;
				gridEXCustomGroupCollection.Add(gridEXCustomGroup);
			}
			GridEXTable table = gridEXCustomGroupCollection.Table;
			for (int i = table.Groups.Count - 1; i >= 0; i--)
			{
				GridEXGroup gridEXGroup = table.Groups[i];
				if (gridEXGroup.CustomGroup != null && !table.CustomGroups.Contains(gridEXGroup.CustomGroup))
				{
					table.Groups.RemoveAt(i);
				}
			}
			return true;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000648D8 File Offset: 0x00062AD8
		private bool p()
		{
			if (!this.n())
			{
				return false;
			}
			GridEXCustomGroupRowCollection gridEXCustomGroupRowCollection = (GridEXCustomGroupRowCollection)this.a;
			gridEXCustomGroupRowCollection.Clear();
			foreach (object obj in this.a)
			{
				GridEXCustomGroupRow gridEXCustomGroupRow = (GridEXCustomGroupRow)obj;
				gridEXCustomGroupRow.a = null;
				gridEXCustomGroupRowCollection.Add(gridEXCustomGroupRow);
			}
			return true;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00064958 File Offset: 0x00062B58
		private bool q()
		{
			GridEXTable a_ = ((GridEXStoredFilterCollection)this.a).a();
			for (int i = 0; i < this.a.Count; i++)
			{
				GridEXStoredFilter gridEXStoredFilter = (GridEXStoredFilter)this.a[i];
				if (gridEXStoredFilter.FilterCondition != null)
				{
					try
					{
						gridEXStoredFilter.FilterCondition.a(a_);
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message, global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						this.a.SelectedIndex = i;
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000649F4 File Offset: 0x00062BF4
		private bool r()
		{
			if (!this.q())
			{
				return false;
			}
			GridEXStoredFilterCollection gridEXStoredFilterCollection = (GridEXStoredFilterCollection)this.a;
			GridEXStoredFilter gridEXStoredFilter = null;
			if (gridEXStoredFilterCollection.a().FilterCondition is GridEXStoredFilter)
			{
				gridEXStoredFilter = (GridEXStoredFilter)gridEXStoredFilterCollection.a().FilterCondition;
			}
			((ISupportInitialize)gridEXStoredFilterCollection.a().GridEX).BeginInit();
			gridEXStoredFilterCollection.Clear();
			GridEXStoredFilter[] array = new GridEXStoredFilter[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXStoredFilter gridEXStoredFilter2 in array)
			{
				gridEXStoredFilter2.a = null;
			}
			gridEXStoredFilterCollection.AddRange(array);
			if (gridEXStoredFilter != null && gridEXStoredFilterCollection.a().FilterCondition == null && gridEXStoredFilter.a() == gridEXStoredFilterCollection)
			{
				gridEXStoredFilterCollection.a().FilterCondition = gridEXStoredFilter;
			}
			((ISupportInitialize)gridEXStoredFilterCollection.a().GridEX).EndInit();
			return true;
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00064AD0 File Offset: 0x00062CD0
		private bool s()
		{
			GridEXDropDownCollection gridEXDropDownCollection = (GridEXDropDownCollection)this.a;
			((ISupportInitialize)gridEXDropDownCollection.GridEX).BeginInit();
			for (int i = gridEXDropDownCollection.Count - 1; i >= 0; i--)
			{
				gridEXDropDownCollection.RemoveAt(i);
			}
			GridEXDropDown[] array = new GridEXDropDown[this.a.Count];
			this.a.CopyTo(array);
			gridEXDropDownCollection.AddRange(array);
			((ISupportInitialize)gridEXDropDownCollection.GridEX).EndInit();
			return true;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00064B40 File Offset: 0x00062D40
		private bool t()
		{
			GridEXColumnCollection gridEXColumnCollection = (GridEXColumnCollection)this.a;
			GridEXColumn[] array = new GridEXColumn[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXColumn gridEXColumn in array)
			{
				if (!gridEXColumnCollection.Contains(gridEXColumn))
				{
					gridEXColumn.a(null);
				}
			}
			gridEXColumnCollection.a(array);
			return true;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00064BA8 File Offset: 0x00062DA8
		private bool u()
		{
			GridEXFormatStyleCollection gridEXFormatStyleCollection = (GridEXFormatStyleCollection)this.a;
			((ISupportInitialize)gridEXFormatStyleCollection.a()).BeginInit();
			gridEXFormatStyleCollection.Clear();
			GridEXFormatStyle[] array = new GridEXFormatStyle[this.a.Count];
			this.a.CopyTo(array);
			foreach (GridEXFormatStyle gridEXFormatStyle in array)
			{
				gridEXFormatStyle.a = null;
			}
			gridEXFormatStyleCollection.AddRange(array);
			((ISupportInitialize)gridEXFormatStyleCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00064C24 File Offset: 0x00062E24
		private bool v()
		{
			GridEXColumnSetCollection gridEXColumnSetCollection = (GridEXColumnSetCollection)this.a;
			((ISupportInitialize)gridEXColumnSetCollection.a()).BeginInit();
			gridEXColumnSetCollection.a(this.a);
			((ISupportInitialize)gridEXColumnSetCollection.a()).EndInit();
			return true;
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00064C60 File Offset: 0x00062E60
		bool JNSI.Support(ToolbarOptions option)
		{
			bool flag = (option & this.a) != ToolbarOptions.None;
			if (flag)
			{
				switch (option)
				{
				case ToolbarOptions.Remove:
					if (this.a.SelectedIndex == -1)
					{
						flag = false;
					}
					break;
				case ToolbarOptions.Add | ToolbarOptions.Remove:
					break;
				case ToolbarOptions.Clear:
					if (this.a.Count == 0)
					{
						flag = false;
					}
					break;
				default:
					if (option != ToolbarOptions.MoveUp)
					{
						if (option == ToolbarOptions.MoveDown)
						{
							if (this.a.SelectedIndex == this.a.Items.Count - 1)
							{
								flag = false;
							}
						}
					}
					else if (this.a.SelectedIndex < 1)
					{
						flag = false;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00064CF8 File Offset: 0x00062EF8
		private void w()
		{
			if (this.a.SelectedObject == null)
			{
				this.c.Enabled = false;
				this.f.Enabled = false;
				this.e.Enabled = false;
				this.b.Enabled = false;
				this.h.Enabled = false;
				return;
			}
			this.c.Enabled = (this.a.Count > 0);
			this.f.Enabled = (this.a.SelectedIndex < this.a.Items.Count - 1);
			this.e.Enabled = (this.a.SelectedIndex > 0);
			this.b.Enabled = (this.a.SelectedIndex != -1);
			if (this.a.SelectedObject is GridEXColumn && ((GridEXColumn)this.a.SelectedObject).HasValueList)
			{
				this.h.Enabled = true;
				return;
			}
			this.h.Enabled = false;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00064E0C File Offset: 0x0006300C
		private void x()
		{
			switch (this.a)
			{
			case JNSDF.CollectionType.Columns:
				this.D();
				return;
			case JNSDF.CollectionType.ColumnSets:
				this.G();
				return;
			case JNSDF.CollectionType.FormatConditions:
				this.H();
				return;
			case JNSDF.CollectionType.FormatStyles:
				this.I();
				return;
			case JNSDF.CollectionType.Groups:
				this.L();
				return;
			case JNSDF.CollectionType.SortKeys:
				this.K();
				return;
			case JNSDF.CollectionType.ChildTables:
				this.O();
				return;
			case JNSDF.CollectionType.DropDowns:
				this.J();
				return;
			case JNSDF.CollectionType.GroupHeaderTotals:
				this.E();
				return;
			case JNSDF.CollectionType.StoredFilters:
				this.F();
				return;
			case JNSDF.CollectionType.CustomGroups:
				this.M();
				return;
			case JNSDF.CollectionType.CustomGroupRows:
				this.N();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00064EAC File Offset: 0x000630AC
		private void y()
		{
			if (this.a.SelectedItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				this.a.Remove(((GridEXValueListItem)this.a.SelectedItem).Value);
				this.c();
				if (selectedIndex < this.a.Items.Count)
				{
					this.a.SelectedIndex = selectedIndex;
				}
				else
				{
					this.a.SelectedIndex = this.a.Items.Count - 1;
					if (this.a.SelectedIndex == -1)
					{
						this.a.SelectedObject = null;
						this.b(EventArgs.Empty);
					}
				}
				if (this.a == JNSDF.CollectionType.ChildTables)
				{
					this.d();
					this.a(EventArgs.Empty);
					return;
				}
				if (this.a == JNSDF.CollectionType.DropDowns)
				{
					this.s();
					this.a(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00064F98 File Offset: 0x00063198
		private void z()
		{
			GridEXColumn gridEXColumn = (GridEXColumn)((GridEXValueListItem)this.a.SelectedItem).Value;
			ValueListDesigner valueListDesigner = new ValueListDesigner();
			valueListDesigner.a(gridEXColumn.ValueList, gridEXColumn.Type, gridEXColumn.GridEX.ag());
			valueListDesigner.ShowDialog();
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00064FEC File Offset: 0x000631EC
		private void A()
		{
			this.a.Clear();
			this.c();
			this.a.SelectedObject = null;
			this.b(EventArgs.Empty);
			if (this.a == JNSDF.CollectionType.ChildTables)
			{
				this.d();
				this.a(EventArgs.Empty);
				return;
			}
			if (this.a == JNSDF.CollectionType.DropDowns)
			{
				this.s();
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00065058 File Offset: 0x00063258
		private void B()
		{
			this.a(this.a.SelectedIndex);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0006506B File Offset: 0x0006326B
		private void C()
		{
			this.b(this.a.SelectedIndex);
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06000F03 RID: 3843 RVA: 0x0006507E File Offset: 0x0006327E
		// (remove) Token: 0x06000F04 RID: 3844 RVA: 0x00065091 File Offset: 0x00063291
		event EventHandler JNSI.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSDF.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDF.a, value);
			}
		}

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06000F05 RID: 3845 RVA: 0x000650A4 File Offset: 0x000632A4
		// (remove) Token: 0x06000F06 RID: 3846 RVA: 0x000650B7 File Offset: 0x000632B7
		event EventHandler JNSI.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSDF.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDF.b, value);
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x000650CC File Offset: 0x000632CC
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSDF.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000650FC File Offset: 0x000632FC
		private void b(EventArgs A_1)
		{
			this.w();
			EventHandler eventHandler = base.Events[JNSDF.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00065130 File Offset: 0x00063330
		private void a(int A_1)
		{
			if (A_1 > 0)
			{
				object value = this.a[A_1];
				int num = A_1 - 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.c();
				this.a.SelectedIndex = num;
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0006518C File Offset: 0x0006338C
		private void b(int A_1)
		{
			if (A_1 < this.a.Count - 1)
			{
				object value = this.a[A_1];
				int num = A_1 + 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.c();
				this.a.SelectedIndex = num;
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000651F4 File Offset: 0x000633F4
		private void a(object A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				if (this.a[i] == A_1)
				{
					this.a.SelectedIndex = i;
					return;
				}
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00065233 File Offset: 0x00063433
		private void b(object A_1)
		{
			this.a.Add(A_1);
			this.c();
			this.a(A_1);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00065250 File Offset: 0x00063450
		private void D()
		{
			JNSBU jnsbu = new JNSBU();
			GridEXTable a_ = ((GridEXColumnCollection)this.a).a();
			GridEXColumn gridEXColumn = jnsbu.a(a_, this.a(typeof(GridEXColumn), global::a.a("ᒬᓘᓕᓞᓖᓗ"), 1), base.FindForm());
			if (gridEXColumn != null)
			{
				this.b(gridEXColumn);
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000652A8 File Offset: 0x000634A8
		private void E()
		{
			this.b(new GridEXGroupHeaderTotal
			{
				a = ((GridEXGroupHeaderTotalCollection)this.a).Table,
				Key = this.a(typeof(GridEXGroupHeaderTotal), global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ"), 1)
			});
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x000652FC File Offset: 0x000634FC
		private void F()
		{
			this.b(new GridEXStoredFilter
			{
				Key = this.a(typeof(GridEXStoredFilter), global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ"), 1),
				a = ((GridEXStoredFilterCollection)this.a).a()
			});
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00065350 File Offset: 0x00063550
		private string a(Type A_1, string A_2, int A_3)
		{
			string text = global::a.a("");
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(global::a.a("ᒴᓎᓢ"), true);
			if (propertyDescriptor != null)
			{
				text = A_2 + A_3;
				foreach (object component in this.a)
				{
					if (string.Compare((string)propertyDescriptor.GetValue(component), text, true) == 0)
					{
						return this.a(A_1, A_2, A_3 + 1);
					}
				}
				return text;
			}
			return text;
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x000653FC File Offset: 0x000635FC
		private void G()
		{
			GridEXColumnSet gridEXColumnSet = new GridEXColumnSet();
			gridEXColumnSet.a((GridEXColumnSetCollection)this.a);
			gridEXColumnSet.Key = this.a(typeof(GridEXColumnSet), global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ"), 1);
			this.b(gridEXColumnSet);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00065448 File Offset: 0x00063648
		private void H()
		{
			GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition();
			gridEXFormatCondition.a((GridEXFormatConditionCollection)this.a);
			gridEXFormatCondition.Key = this.a(typeof(GridEXFormatCondition), global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), 1);
			this.b(gridEXFormatCondition);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00065494 File Offset: 0x00063694
		private void I()
		{
			this.b(new GridEXFormatStyle
			{
				a = (GridEXFormatStyleCollection)this.a,
				Key = this.a(typeof(GridEXFormatStyle), global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), 1)
			});
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x000654E0 File Offset: 0x000636E0
		private void J()
		{
			try
			{
				GridEXDropDown gridEXDropDown = new GridEXDropDown();
				gridEXDropDown.Key = this.a(typeof(GridEXDropDown), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗ"), 1);
				((IList)this.a).Add(gridEXDropDown);
				JNSG jnsg = new JNSG();
				GridEX gridEX = ((GridEXDropDownCollection)this.a).GridEX;
				jnsg.b = gridEX;
				if (jnsg.a(gridEXDropDown, gridEX.Container) == DialogResult.OK)
				{
					this.b(gridEXDropDown);
					if (jnsg.a != null && jnsg.a.EditType != EditType.MultiColumnCombo && jnsg.a.EditType != EditType.MultiColumnDropDown)
					{
						jnsg.a.EditType = EditType.MultiColumnCombo;
						jnsg.a.CompareTarget = ColumnCompareTarget.Text;
						jnsg.a.DefaultGroupInterval = GroupInterval.Text;
						jnsg.a.DropDown = gridEXDropDown;
					}
					this.s();
					this.a(EventArgs.Empty);
					this.b(EventArgs.Empty);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000655F0 File Offset: 0x000637F0
		private void K()
		{
			GridEXSortKey gridEXSortKey = new GridEXSortKey();
			gridEXSortKey.a((GridEXSortKeyCollection)this.a);
			this.b(gridEXSortKey);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0006561C File Offset: 0x0006381C
		private void L()
		{
			this.b(new GridEXGroup
			{
				a = ((GridEXGroupCollection)this.a).a()
			});
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0006564C File Offset: 0x0006384C
		private void M()
		{
			this.b(new GridEXCustomGroup
			{
				Key = this.a(typeof(GridEXCustomGroup), global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ"), 1),
				a = ((GridEXCustomGroupCollection)this.a).Table
			});
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x000656A0 File Offset: 0x000638A0
		private void N()
		{
			this.b(new GridEXCustomGroupRow
			{
				a = ((GridEXCustomGroupRowCollection)this.a).a()
			});
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x000656D0 File Offset: 0x000638D0
		private void O()
		{
			this.b(new GridEXTable
			{
				Key = this.a(typeof(GridEXTable), global::a.a("ᒽᓊᓋᓕᓎ"), 1)
			});
			this.d();
			this.a(EventArgs.Empty);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00065720 File Offset: 0x00063920
		private void P()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSDF));
			this.a = new ToolBar();
			this.j = new ToolBarButton();
			this.k = new ToolBarButton();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
			this.g = new ToolBarButton();
			this.h = new ToolBarButton();
			this.i = new ToolBarButton();
			this.a = new ImageList(this.a);
			this.a = new ListBox();
			this.a = new Splitter();
			this.a = new PropertyGrid();
			base.SuspendLayout();
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Buttons.AddRange(new ToolBarButton[]
			{
				this.j,
				this.k,
				this.a,
				this.b,
				this.c,
				this.d,
				this.e,
				this.f,
				this.g,
				this.h,
				this.i
			});
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓋᒸᓙᓎᓛᓊᓝᓒᓘᓗᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(634, 26);
			this.a.TabIndex = 3;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.j.ImageIndex = 7;
			this.j.Name = global::a.a("ᓝᓋᓝᓗᒰᓛᓘᓞᓙᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.j.Pushed = true;
			this.j.Style = ToolBarButtonStyle.ToggleButton;
			this.j.Tag = global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓘᓙᓜ");
			this.k.Name = global::a.a("ᒽᓘᓘᓕᒼᓎᓙᒜ");
			this.k.Style = ToolBarButtonStyle.Separator;
			this.a.ImageIndex = 0;
			this.a.Name = global::a.a("ᓝᓋᓝᓗᒪᓍᓍ");
			this.a.Tag = global::a.a("ᒪᓍᓍ");
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.b.ImageIndex = 1;
			this.b.Name = global::a.a("ᓝᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.b.Tag = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.c.ImageIndex = 2;
			this.c.Name = global::a.a("ᓝᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.c.Tag = global::a.a("ᒬᓕᓎᓊᓛ");
			this.c.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.d.Name = global::a.a("ᓝᓘᓘᓕᒼᓎᓙᒚ");
			this.d.Style = ToolBarButtonStyle.Separator;
			this.e.ImageIndex = 3;
			this.e.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.e.Tag = global::a.a("ᒾᓙ");
			this.f.ImageIndex = 4;
			this.f.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.f.Tag = global::a.a("ᒭᓘᓠᓗ");
			this.g.Name = global::a.a("ᓝᓘᓘᓕᒼᓎᓙᒛ");
			this.g.Style = ToolBarButtonStyle.Separator;
			this.h.Enabled = false;
			this.h.ImageIndex = 5;
			this.h.Name = global::a.a("ᓝᓋᓝᓗᒿᓊᓕᓞᓎᒵᓒᓜᓝ");
			this.h.Tag = global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ");
			this.h.Text = global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝᒗᒗᒗ");
			this.i.ImageIndex = 6;
			this.i.Name = global::a.a("ᓝᓋᓝᓗᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ");
			this.i.Tag = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ");
			this.i.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ");
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a(""));
			this.a.Images.SetKeyName(5, global::a.a(""));
			this.a.Images.SetKeyName(6, global::a.a(""));
			this.a.Images.SetKeyName(7, global::a.a(""));
			this.a.Dock = DockStyle.Left;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.FormattingEnabled = true;
			this.a.IntegralHeight = false;
			this.a.Location = new Point(0, 26);
			this.a.Name = global::a.a("ᓕᓒᓜᓝ");
			this.a.Size = new Size(175, 382);
			this.a.TabIndex = 4;
			this.a.DrawItem += this.a;
			this.a.Resize += this.a;
			this.a.SelectedIndexChanged += this.b;
			this.a.BackColor = SystemColors.Control;
			this.a.Location = new Point(175, 26);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 382);
			this.a.TabIndex = 6;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Fill;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(183, 26);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.Size = new Size(451, 382);
			this.a.TabIndex = 7;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎ");
			base.Size = new Size(634, 408);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00065F0C File Offset: 0x0006410C
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (A_2.ChangedItem.Label == global::a.a("ᒴᓎᓢ") || (A_2.ChangedItem.Label == global::a.a("ᒰᓛᓘᓞᓙᒬᓊᓙᓝᓒᓘᓗ") && this.a is GridEXCustomGroupRowCollection))
			{
				int selectedIndex = this.a.SelectedIndex;
				this.c();
				this.a.SelectedIndex = selectedIndex;
			}
			else if (A_2.ChangedItem.Label == global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"))
			{
				this.b(EventArgs.Empty);
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00065FB0 File Offset: 0x000641B0
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string key;
			if (A_2.Button.Tag != null && (key = (string)A_2.Button.Tag) != null)
			{
				if (<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.b == null)
				{
					<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.b = new Dictionary<string, int>(8)
					{
						{
							global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓘᓙᓜ"),
							0
						},
						{
							global::a.a("ᒪᓍᓍ"),
							1
						},
						{
							global::a.a("ᒻᓎᓖᓘᓟᓎ"),
							2
						},
						{
							global::a.a("ᒬᓕᓎᓊᓛ"),
							3
						},
						{
							global::a.a("ᒾᓙ"),
							4
						},
						{
							global::a.a("ᒭᓘᓠᓗ"),
							5
						},
						{
							global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ"),
							6
						},
						{
							global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᓜ"),
							7
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.b.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						if (A_2.Button.Pushed)
						{
							this.a.PropertySort = PropertySort.CategorizedAlphabetical;
							this.a(true);
						}
						else
						{
							this.a.PropertySort = PropertySort.Alphabetical;
							this.a(false);
						}
						break;
					case 1:
						this.x();
						break;
					case 2:
						this.y();
						break;
					case 3:
						this.A();
						break;
					case 4:
						this.B();
						break;
					case 5:
						this.C();
						break;
					case 6:
						this.z();
						break;
					case 7:
						this.Q();
						break;
					}
				}
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0006613C File Offset: 0x0006433C
		private void Q()
		{
			GridEXTable gridEXTable = ((GridEXColumnSetCollection)this.a).a;
			if (gridEXTable != null)
			{
				this.v();
				JNSBO jnsbo = new JNSBO();
				if (jnsbo.a(gridEXTable.GridEX, gridEXTable) == DialogResult.Cancel)
				{
					this.a = null;
					this.a();
					this.a(EventArgs.Empty);
					return;
				}
				this.a();
			}
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0006619C File Offset: 0x0006439C
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index > -1)
			{
				int num = A_2.Bounds.X + 2;
				if (this.a != null)
				{
					A_2.Graphics.DrawImageUnscaled(this.a, num, A_2.Bounds.Top + (A_2.Bounds.Height - this.a.Height) / 2);
					num += this.a.Width + 2;
				}
				JNSCC jnscc = new JNSCC(true);
				Rectangle a_ = new Rectangle(num, A_2.Bounds.Y, A_2.Bounds.Right - num, A_2.Bounds.Height);
				string text = ((GridEXValueListItem)this.a.Items[A_2.Index]).Text;
				if (!JNSDI.b(text))
				{
					text = JNSDI.a(text);
				}
				jnscc.a(A_2.Graphics, text, a_, this.a.Font, A_2.ForeColor);
				jnscc.c();
			}
			if ((A_2.State & DrawItemState.Focus) != DrawItemState.None)
			{
				A_2.DrawFocusRectangle();
			}
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000662C8 File Offset: 0x000644C8
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Refresh();
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000662D8 File Offset: 0x000644D8
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex == -1)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = ((GridEXValueListItem)this.a.SelectedItem).Value;
			}
			this.b(EventArgs.Empty);
		}

		// Token: 0x04000511 RID: 1297
		private IContainer a;

		// Token: 0x04000512 RID: 1298
		private EventHandler a;

		// Token: 0x04000513 RID: 1299
		private ICollection a;

		// Token: 0x04000514 RID: 1300
		private JNSDF.CollectionType a;

		// Token: 0x04000515 RID: 1301
		private ToolBar a;

		// Token: 0x04000516 RID: 1302
		private ToolBarButton a;

		// Token: 0x04000517 RID: 1303
		private ToolBarButton b;

		// Token: 0x04000518 RID: 1304
		private ToolBarButton c;

		// Token: 0x04000519 RID: 1305
		private ToolBarButton d;

		// Token: 0x0400051A RID: 1306
		private ToolBarButton e;

		// Token: 0x0400051B RID: 1307
		private ToolBarButton f;

		// Token: 0x0400051C RID: 1308
		private ToolBarButton g;

		// Token: 0x0400051D RID: 1309
		private ImageList a;

		// Token: 0x0400051E RID: 1310
		private ListBox a;

		// Token: 0x0400051F RID: 1311
		private Splitter a;

		// Token: 0x04000520 RID: 1312
		private PropertyGrid a;

		// Token: 0x04000521 RID: 1313
		private ToolBarButton h;

		// Token: 0x04000522 RID: 1314
		private ToolBarButton i;

		// Token: 0x04000523 RID: 1315
		private ToolBarButton j;

		// Token: 0x04000524 RID: 1316
		private ToolBarButton k;

		// Token: 0x04000525 RID: 1317
		private ArrayList a;

		// Token: 0x04000526 RID: 1318
		private Image a;

		// Token: 0x04000527 RID: 1319
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x04000528 RID: 1320
		private static object a = new object();

		// Token: 0x04000529 RID: 1321
		private static object b = new object();

		// Token: 0x020001B3 RID: 435
		private enum CollectionType
		{
			// Token: 0x04000C0B RID: 3083
			None,
			// Token: 0x04000C0C RID: 3084
			Columns,
			// Token: 0x04000C0D RID: 3085
			ColumnSets,
			// Token: 0x04000C0E RID: 3086
			FormatConditions,
			// Token: 0x04000C0F RID: 3087
			FormatStyles,
			// Token: 0x04000C10 RID: 3088
			Groups,
			// Token: 0x04000C11 RID: 3089
			SortKeys,
			// Token: 0x04000C12 RID: 3090
			ChildTables,
			// Token: 0x04000C13 RID: 3091
			DropDowns,
			// Token: 0x04000C14 RID: 3092
			GroupHeaderTotals,
			// Token: 0x04000C15 RID: 3093
			StoredFilters,
			// Token: 0x04000C16 RID: 3094
			CustomGroups,
			// Token: 0x04000C17 RID: 3095
			CustomGroupRows
		}
	}
}
