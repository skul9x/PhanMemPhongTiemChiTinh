using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000066 RID: 102
	public class GridEXCell
	{
		// Token: 0x06000FF9 RID: 4089 RVA: 0x00069288 File Offset: 0x00067488
		internal GridEXCell(GridEXRow row, GridEXColumn column)
		{
			this.a = row;
			this.a = column;
			this.a = row.a(column, false);
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x000692E2 File Offset: 0x000674E2
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x000692EA File Offset: 0x000674EA
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x00069301 File Offset: 0x00067501
		public string ToolTipText
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.b;
			}
			set
			{
				if (this.ToolTipText != value)
				{
					this.f();
					this.a.b = value;
				}
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00069323 File Offset: 0x00067523
		internal string a()
		{
			if (this.ToolTipText != null)
			{
				return this.ToolTipText;
			}
			if (this.Column != null)
			{
				return this.Column.a();
			}
			return global::a.a("");
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00069352 File Offset: 0x00067552
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0006935A File Offset: 0x0006755A
		internal void a()
		{
			this.a = null;
			this.a = null;
			this.a = null;
			this.a = global::a.a("");
			this.a = null;
			this.a = null;
			this.a = null;
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00069398 File Offset: 0x00067598
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x00069410 File Offset: 0x00067610
		public object Value
		{
			get
			{
				if (this.a.ActAsSelector)
				{
					if (this.a.RowType == RowType.Record || this.a.RowType == RowType.NewRecord)
					{
						return this.a.IsChecked;
					}
					return null;
				}
				else
				{
					if (this.a || this.a.BoundMode == ColumnBoundMode.UnboundFetch)
					{
						return this.a;
					}
					return this.a.a(this.a);
				}
			}
			set
			{
				if (this.a.BoundMode == ColumnBoundMode.Bound && !this.a.h && this.a.GridEX != null && this.a.GridEX.UpdateMode == UpdateMode.RowUpdate && this.a.GridEX.GetRow() == this.a)
				{
					this.a.GridEX.SetValue(this.a, value);
					return;
				}
				if (this.a.RowType == RowType.GroupHeader || this.a.RowType == RowType.TotalRow || this.a.RowType == RowType.GroupFooter)
				{
					if (this.a.g)
					{
						this.a(value, false);
						if (this.Row.RowType == RowType.GroupHeader)
						{
							GridEXGroupHeaderTotal gridEXGroupHeaderTotal = this.c as GridEXGroupHeaderTotal;
							if (gridEXGroupHeaderTotal != null)
							{
								this.Text = gridEXGroupHeaderTotal.a(value);
								return;
							}
							this.Text = string.Concat(value);
							return;
						}
					}
				}
				else
				{
					if (!this.a.f && !this.a.h)
					{
						throw new InvalidOperationException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓜᓎᓝᒗᒉᒿᓊᓕᓞᓎᓜᒉᓒᓗᒉᓌᓎᓕᓕᓜᒉᓌᓊᓗᒉᓋᓎᒉᓜᓎᓝᒉᓘᓗᓕᓢᒉᓒᓏᒉᓝᓑᓎᓢᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓛᓘᓠᒉᓒᓗᒉᓝᓑᓎᒉᒰᓛᓒᓍᒮᓁᒉᓌᓘᓗᓝᓛᓘᓕᒉᓘᓛᒉᓊᒉᓠᓑᓎᓗᒉᓊᓗᒉᓎᓍᓒᓝᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓑᓊᓜᒉᓋᓎᓎᓗᒉᓜᓝᓊᓛᓝᓎᓍᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᒫᓎᓐᓒᓗᒮᓍᓒᓝᒉᓖᓎᓝᓑᓘᓍᒉᓒᓗᒉᓝᓑᓎᒉᒰᓛᓒᓍᒮᓁᒻᓘᓠᒉᓝᓑᓊᓝᒉᓘᓠᓗᓜᒉᓝᓑᓎᒉᓌᓎᓕᓕᒗ"));
					}
					if (this.a.RowType == RowType.Record || this.a.RowType == RowType.NewRecord)
					{
						if (this.a.BoundMode != ColumnBoundMode.UnboundFetch && !this.a.h)
						{
							throw new InvalidOperationException();
						}
					}
					else if (this.a.RowType == RowType.GroupHeader)
					{
						throw new InvalidOperationException();
					}
					if (this.a.h && this.a.BoundMode != ColumnBoundMode.UnboundFetch && this.a.DataRow != null)
					{
						this.a.a(this.a.a(), value);
						value = this.a.a(this.a);
					}
					this.a = value;
					this.a = true;
					this.b = false;
					this.f = false;
					if (this.b != null)
					{
						this.a = null;
					}
				}
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x000695FC File Offset: 0x000677FC
		internal void a(object A_1, bool A_2)
		{
			if (this.a.ActAsSelector && this.a.RowType == RowType.Record)
			{
				if (A_1 is bool)
				{
					this.a.IsChecked = (bool)A_1;
					this.DataChanged = true;
				}
				return;
			}
			if (this.a != A_1 || !this.a)
			{
				if (!this.c)
				{
					this.b = this.a;
					this.c = true;
				}
				this.a = A_1;
				this.a = true;
				this.b = false;
				this.f = false;
				if (this.b == this.a)
				{
					this.a = null;
				}
				if (A_2)
				{
					this.DataChanged = true;
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x000696AB File Offset: 0x000678AB
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x000696B4 File Offset: 0x000678B4
		public bool DataChanged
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
					if (this.a != null)
					{
						if (this.d)
						{
							this.a.b(true);
							return;
						}
						if (this.a.BoundMode != ColumnBoundMode.UnboundFetch)
						{
							this.a = false;
							this.b = false;
							this.f = false;
							return;
						}
						if (this.c && this.a)
						{
							this.a = this.b;
							this.b = false;
							this.f = false;
						}
					}
				}
			}
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0006973C File Offset: 0x0006793C
		internal void b()
		{
			this.a = false;
			this.b = false;
			this.f = false;
			this.b = null;
			this.c = false;
			this.d = false;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00069768 File Offset: 0x00067968
		internal void c()
		{
			this.a = false;
			this.b = false;
			this.f = false;
			if (this.a != null)
			{
				this.a.a = null;
			}
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x00069793 File Offset: 0x00067993
		internal void d()
		{
			if (this.a != null && this.a.a != null)
			{
				this.b = false;
				this.f = false;
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x000697B8 File Offset: 0x000679B8
		internal string b()
		{
			return this.b;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x000697C0 File Offset: 0x000679C0
		internal void a(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x000697C9 File Offset: 0x000679C9
		internal bool a()
		{
			return this.d;
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000697D1 File Offset: 0x000679D1
		internal void a(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x000697DC File Offset: 0x000679DC
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x00069904 File Offset: 0x00067B04
		public string Text
		{
			get
			{
				if (this.a != null && this.a.a != null)
				{
					return this.a.a;
				}
				if (!this.b)
				{
					if ((this.a != null && this.a.RowType == RowType.TotalRow) || this.a.RowType == RowType.GroupFooter)
					{
						this.a = this.a.a(this.Value);
					}
					else
					{
						if (this.a != null && this.a.RowType == RowType.GroupHeader)
						{
							return global::a.a("");
						}
						if (this.a != null && this.a.RowType == RowType.FilterRow)
						{
							if (JNSDI.a(this.Value))
							{
								return global::a.a("");
							}
							if (this.a.CompareTarget == ColumnCompareTarget.Text)
							{
								return string.Concat(this.Value);
							}
							this.a = this.a.a(this.Value, true);
						}
						else
						{
							this.a = this.a.a(this.Value, true);
						}
					}
					this.b = true;
					return this.a;
				}
				return this.a;
			}
			set
			{
				if (value != this.Text || !this.b)
				{
					this.f();
					this.a.a = value;
					this.a = value;
					this.b = true;
					this.c(false);
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x00069944 File Offset: 0x00067B44
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00069A08 File Offset: 0x00067C08
		public string ImageKey
		{
			get
			{
				if (this.a != null && !string.IsNullOrEmpty(this.a.c))
				{
					return this.a.c;
				}
				if (this.a.ValueList != null && this.a.ValueList.ReplaceValues)
				{
					object value = this.Value;
					if (value == null)
					{
						return this.a.ImageKey;
					}
					GridEXValueListItem gridEXValueListItem = this.a.ValueList[value];
					if (gridEXValueListItem == null)
					{
						return this.a.ImageKey;
					}
					return gridEXValueListItem.ImageKey;
				}
				else
				{
					if (this.a.RowType != RowType.GroupFooter && this.a.RowType != RowType.TotalRow)
					{
						return this.a.ImageKey;
					}
					return global::a.a("");
				}
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.ImageKey != value)
				{
					this.f();
					this.a.c = value;
					if (value.Length > 0)
					{
						this.a.a = new int?(-1);
					}
					this.a.d(false);
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00069A6C File Offset: 0x00067C6C
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00069B30 File Offset: 0x00067D30
		public int ImageIndex
		{
			get
			{
				if (this.a != null && this.a.a.GetValueOrDefault(-1) != -1)
				{
					return this.a.a.GetValueOrDefault(-1);
				}
				if (this.a.ValueList != null && this.a.ValueList.ReplaceValues)
				{
					object value = this.Value;
					if (value == null)
					{
						return this.a.ImageIndex;
					}
					GridEXValueListItem gridEXValueListItem = this.a.ValueList[value];
					if (gridEXValueListItem == null)
					{
						return this.a.ImageIndex;
					}
					return gridEXValueListItem.ImageIndex;
				}
				else
				{
					if (this.a.RowType != RowType.GroupFooter && this.a.RowType != RowType.TotalRow)
					{
						return this.a.ImageIndex;
					}
					return -1;
				}
			}
			set
			{
				if (value != this.ImageIndex)
				{
					this.f();
					this.a.a = new int?(value);
					if (value != -1)
					{
						this.a.c = global::a.a("");
					}
					this.a.d(false);
				}
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00069B82 File Offset: 0x00067D82
		internal bool b()
		{
			return this.e;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00069B8A File Offset: 0x00067D8A
		internal void b(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00069B94 File Offset: 0x00067D94
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x00069D2B File Offset: 0x00067F2B
		public Image Image
		{
			get
			{
				if (this.a != null && this.a.a())
				{
					return this.a.a();
				}
				Image image = this.a;
				if (image == null && !this.f)
				{
					if (this.a.RowType == RowType.Record && this.a.DataRow == null)
					{
						return null;
					}
					this.b = null;
					if (this.a.ValueList != null && this.a.ValueList.ReplaceValues)
					{
						object value = this.Value;
						if (!JNSDI.a(value))
						{
							GridEXValueListItem gridEXValueListItem = this.a.ValueList[value];
							if (gridEXValueListItem == null)
							{
								this.b = this.a.Image;
							}
							else
							{
								this.b = gridEXValueListItem.Image;
							}
						}
					}
					else if (this.a.DropDown != null && this.a.DropDown.ReplaceValues && this.a.DropDown.ImageColumn != null)
					{
						object value2 = this.Value;
						this.b = this.a.DropDown.a(value2);
					}
					this.f = true;
					this.a = this.b;
					image = this.b;
				}
				if (image == null)
				{
					if (this.a.RowType == RowType.Record)
					{
						image = this.a.Image;
					}
					else if (this.a.RowType == RowType.NewRecord && this.a.GridEX != null && this.a == this.a.GridEX.CurrentRow)
					{
						image = this.a.Image;
					}
				}
				return image;
			}
			set
			{
				if (value != this.Image)
				{
					this.f();
					this.a.a(value);
					this.a.d(true);
				}
			}
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00069D54 File Offset: 0x00067F54
		internal Image a(ImageList A_1)
		{
			Image image = this.Image;
			if (image == null && A_1 != null)
			{
				string imageKey = this.ImageKey;
				if (imageKey.Length > 0 && A_1.Images.ContainsKey(imageKey))
				{
					return A_1.Images[imageKey];
				}
				int imageIndex = this.ImageIndex;
				if (imageIndex >= 0 && imageIndex < A_1.Images.Count)
				{
					image = A_1.Images[imageIndex];
				}
			}
			return image;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00069DC2 File Offset: 0x00067FC2
		internal bool c()
		{
			return this.ImageKey.Length > 0 || this.ImageIndex != -1;
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00069DE0 File Offset: 0x00067FE0
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00069DE8 File Offset: 0x00067FE8
		public Size ImageSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00069DFF File Offset: 0x00067FFF
		internal GridEXFormatStyle a()
		{
			return this.a;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00069E07 File Offset: 0x00068007
		internal void e()
		{
			this.a = null;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00069E10 File Offset: 0x00068010
		internal void a(GridEXFormatStyle A_1, bool A_2)
		{
			if (this.a == null || !A_2)
			{
				this.a = new GridEXFormatStyle(A_1);
				return;
			}
			GridEXFormatStyle gridEXFormatStyle = this.a;
			this.a = this.a.a(A_1);
			gridEXFormatStyle.d();
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00069E54 File Offset: 0x00068054
		private void f()
		{
			if (this.a == null && this.a != null)
			{
				this.a = this.a.a(this.a, true);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x00069E7E File Offset: 0x0006807E
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x00069E95 File Offset: 0x00068095
		public GridEXFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.a;
			}
			set
			{
				if (this.FormatStyle != value)
				{
					this.f();
					this.a.a = value;
				}
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00069EB2 File Offset: 0x000680B2
		private void c(bool A_1)
		{
			if (this.a != null)
			{
				this.a.d(A_1);
			}
		}

		// Token: 0x04000552 RID: 1362
		private JNSCI a;

		// Token: 0x04000553 RID: 1363
		private GridEXRow a;

		// Token: 0x04000554 RID: 1364
		private GridEXColumn a;

		// Token: 0x04000555 RID: 1365
		private object a;

		// Token: 0x04000556 RID: 1366
		private bool a;

		// Token: 0x04000557 RID: 1367
		private string a = global::a.a("");

		// Token: 0x04000558 RID: 1368
		internal bool b;

		// Token: 0x04000559 RID: 1369
		private bool c;

		// Token: 0x0400055A RID: 1370
		private object b;

		// Token: 0x0400055B RID: 1371
		private bool d;

		// Token: 0x0400055C RID: 1372
		private string b = global::a.a("");

		// Token: 0x0400055D RID: 1373
		private bool e;

		// Token: 0x0400055E RID: 1374
		private Image a;

		// Token: 0x0400055F RID: 1375
		private Image b;

		// Token: 0x04000560 RID: 1376
		private bool f;

		// Token: 0x04000561 RID: 1377
		private Size a = Size.Empty;

		// Token: 0x04000562 RID: 1378
		private GridEXFormatStyle a;

		// Token: 0x04000563 RID: 1379
		internal object c;
	}
}
