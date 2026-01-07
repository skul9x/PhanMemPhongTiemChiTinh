using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000024 RID: 36
	internal class JNSN
	{
		// Token: 0x06000895 RID: 2197 RVA: 0x00047676 File Offset: 0x00045876
		internal JNSN(LayoutItemType type, JNSL owner, GridEXColumn column) : this(type, owner, column, Rectangle.Empty)
		{
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00047688 File Offset: 0x00045888
		internal JNSN(LayoutItemType type, JNSL owner, GridEXColumn column, Rectangle rect)
		{
			this.a = column;
			this.a = owner;
			this.a = rect;
			this.a = type;
			if (type <= LayoutItemType.ColumnSetHeader)
			{
				if (type != LayoutItemType.ColumnHeader)
				{
					switch (type)
					{
					case LayoutItemType.RowHeader:
						this.b = (BorderFlags.Right | BorderFlags.Bottom);
						return;
					case LayoutItemType.ExpandBox:
					case LayoutItemType.GroupExpandBox:
					case LayoutItemType.GroupIndent:
					case LayoutItemType.GroupByBoxConnector:
						break;
					case LayoutItemType.Connector:
						this.d = -1;
						return;
					case LayoutItemType.NewRowSeparator:
					case LayoutItemType.TotalRowSeparator:
						this.b = (BorderFlags.Right | BorderFlags.Bottom | BorderFlags.ConnectorTop);
						break;
					case LayoutItemType.ColumnSetHeader:
						goto IL_9A;
					default:
						return;
					}
					return;
				}
			}
			else if (type != LayoutItemType.EmptyHeader)
			{
				if (type != LayoutItemType.TableHeader)
				{
					return;
				}
				this.b = (BorderFlags.Right | BorderFlags.Bottom);
				return;
			}
			IL_9A:
			this.b = (BorderFlags.Bottom | BorderFlags.ConnectorRight);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00047749 File Offset: 0x00045949
		internal ButtonStyle a()
		{
			if (this.a != null && this.a == LayoutItemType.CellColumnButton)
			{
				return this.a.ButtonStyle;
			}
			return this.a;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0004776F File Offset: 0x0004596F
		internal void a(ButtonStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00047778 File Offset: 0x00045978
		internal JNSN a()
		{
			if (this.a != null)
			{
				foreach (JNSN jnsn in this.a)
				{
					if (jnsn.a == LayoutItemType.CellDropDownButton)
					{
						return jnsn;
					}
				}
			}
			return null;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000477B8 File Offset: 0x000459B8
		internal static string a(GridEX A_0, ConditionOperator A_1)
		{
			switch (A_1)
			{
			case ConditionOperator.Equal:
				return global::a.a("ᒦ");
			case ConditionOperator.NotEqual:
				return global::a.a("ᒥᒧ");
			case ConditionOperator.GreaterThan:
				return global::a.a("ᒧ");
			case ConditionOperator.LessThan:
				return global::a.a("ᒥ");
			case ConditionOperator.GreaterThanOrEqualTo:
				return global::a.a("ᒧᒦ");
			case ConditionOperator.LessThanOrEqualTo:
				return global::a.a("ᒥᒦ");
			case ConditionOperator.Contains:
				return global::a.a("ᒓᒽᒓ");
			case ConditionOperator.NotContains:
				return global::a.a("ᓤᒓᒽᒓᓦ");
			case ConditionOperator.BeginsWith:
				return global::a.a("ᒽᒓ");
			case ConditionOperator.EndsWith:
				return global::a.a("ᒓᒽ");
			case ConditionOperator.IsEmpty:
				return A_0.BuiltInTexts[GridEXBuiltInText.FilterRowConditionIsEmpty];
			case ConditionOperator.NotIsEmpty:
				return A_0.BuiltInTexts[GridEXBuiltInText.FilterRowConditionNotIsEmpty];
			}
			return global::a.a("ᒉ");
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000478A8 File Offset: 0x00045AA8
		internal static Image a(ConditionOperator A_0)
		{
			Image result = null;
			switch (A_0)
			{
			case ConditionOperator.Equal:
				result = JNSDI.a(JNSCD.L(), Color.Magenta);
				break;
			case ConditionOperator.NotEqual:
				result = JNSDI.a(JNSCD.Q(), Color.Magenta);
				break;
			case ConditionOperator.GreaterThan:
				result = JNSDI.a(JNSCD.M(), Color.Magenta);
				break;
			case ConditionOperator.LessThan:
				result = JNSDI.a(JNSCD.O(), Color.Magenta);
				break;
			case ConditionOperator.GreaterThanOrEqualTo:
				result = JNSDI.a(JNSCD.N(), Color.Magenta);
				break;
			case ConditionOperator.LessThanOrEqualTo:
				result = JNSDI.a(JNSCD.P(), Color.Magenta);
				break;
			case ConditionOperator.Contains:
				result = JNSDI.a(JNSCD.J(), Color.Magenta);
				break;
			case ConditionOperator.BeginsWith:
				result = JNSDI.a(JNSCD.H(), Color.Magenta);
				break;
			case ConditionOperator.EndsWith:
				result = JNSDI.a(JNSCD.K(), Color.Magenta);
				break;
			case ConditionOperator.IsEmpty:
			case ConditionOperator.NotIsEmpty:
				result = JNSDI.a(JNSCD.R(), Color.Magenta);
				break;
			}
			return result;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000479C0 File Offset: 0x00045BC0
		internal void a(JNSDD A_1, bool A_2, Graphics A_3, Font A_4, bool A_5)
		{
			if (this.a)
			{
				return;
			}
			this.a = true;
			ButtonStyle a_ = ButtonStyle.Ellipsis;
			Image a_2 = null;
			string a_3 = global::a.a("");
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			int num = 0;
			if (this.a == LayoutItemType.ColumnHeader)
			{
				if (this.a.ShowRowSelector && this.a.UseHeaderSelector)
				{
					this.a = new JNSN[1];
					Rectangle rectangle = this.a;
					rectangle.X += this.b;
					this.a[0] = this.a(ref rectangle);
					this.b += 16;
				}
			}
			else if (this.a == LayoutItemType.Cell || this.a == LayoutItemType.CardCell)
			{
				if (this.a.Table.a() == this.a)
				{
					num = JNSEE.a(this.a.GridEXRow.a()) + 1;
					num *= this.a.Table.c();
					this.b += num;
					flag4 = JNSEE.b(this.a.GridEXRow.a());
				}
				if (this.a.ShowRowSelector)
				{
					this.b += 16;
					flag5 = true;
				}
				flag = (this.a.ButtonStyle != ButtonStyle.NoButton);
				a_2 = this.a.ButtonImage;
				a_3 = this.a.ButtonText;
				a_ = this.a.ButtonStyle;
				switch (this.a.EditType)
				{
				case EditType.CalendarDropDown:
				case EditType.CalendarCombo:
				case EditType.Combo:
				case EditType.DropDownList:
				case EditType.MultiColumnCombo:
				case EditType.MultiColumnDropDown:
					flag2 = true;
					break;
				case EditType.IntegerUpDown:
				case EditType.IntegerUpDownCombo:
				case EditType.ValueListUpDown:
				case EditType.ValueListUpDownCombo:
					flag3 = true;
					break;
				}
				if (this.a.ButtonStyle == ButtonStyle.ButtonCell)
				{
					flag2 = false;
					flag3 = false;
				}
			}
			else if (this.a == LayoutItemType.FilterRowCell)
			{
				FilterEditType filterEditType = this.a.FilterEditType;
				EditType editType = EditType.NoEdit;
				switch (filterEditType)
				{
				case FilterEditType.TextBox:
					editType = EditType.TextBox;
					break;
				case FilterEditType.SameAsEditType:
					editType = this.a.EditType;
					break;
				case FilterEditType.Combo:
					editType = EditType.Combo;
					break;
				case FilterEditType.DropDownList:
					editType = EditType.DropDownList;
					break;
				case FilterEditType.CalendarCombo:
					editType = EditType.CalendarCombo;
					break;
				case FilterEditType.CalendarDropDown:
					editType = EditType.CalendarDropDown;
					break;
				case FilterEditType.CheckBox:
					editType = EditType.CheckBox;
					break;
				}
				switch (this.a.a())
				{
				case FilterRowButtonStyle.None:
					flag = false;
					break;
				case FilterRowButtonStyle.ClearButton:
					flag = true;
					a_ = ButtonStyle.Image;
					a_2 = JNSDI.a(JNSCD.C(), Color.Magenta);
					break;
				case FilterRowButtonStyle.ConditionOperatorDropDown:
					flag = true;
					a_ = ButtonStyle.Image;
					a_2 = JNSN.a(this.a.FilterRowComparison);
					break;
				}
				if (this.a.ActAsSelector)
				{
					flag = false;
					editType = EditType.NoEdit;
				}
				switch (editType)
				{
				case EditType.CalendarDropDown:
				case EditType.CalendarCombo:
				case EditType.Combo:
				case EditType.DropDownList:
				case EditType.MultiColumnCombo:
				case EditType.MultiColumnDropDown:
					flag2 = true;
					break;
				case EditType.IntegerUpDown:
				case EditType.IntegerUpDownCombo:
				case EditType.ValueListUpDown:
				case EditType.ValueListUpDownCombo:
					flag3 = true;
					break;
				}
			}
			int num2 = 0;
			if (flag)
			{
				num2++;
			}
			if (flag2)
			{
				num2++;
			}
			if (flag3)
			{
				num2 += 3;
			}
			if (flag4)
			{
				num2++;
			}
			if (flag5)
			{
				num2++;
			}
			if (num2 == 0)
			{
				return;
			}
			this.a = new JNSN[num2];
			num2--;
			Rectangle rectangle2 = this.a;
			rectangle2.X += num;
			rectangle2.Width -= num;
			if (this.h())
			{
				rectangle2.Width--;
			}
			if (flag)
			{
				JNSN jnsn = this.a(ref rectangle2, A_1, a_, a_2, a_3, A_4, A_3, A_5);
				if (this.a == LayoutItemType.FilterRowCell)
				{
					if (this.a.a() == FilterRowButtonStyle.ClearButton)
					{
						jnsn.a = LayoutItemType.FilterClearButton;
					}
					else
					{
						jnsn.a = LayoutItemType.FilterRowDropDown;
						if (this.a.FilterRowComparison == ConditionOperator.IsEmpty || this.a.FilterRowComparison == ConditionOperator.NotIsEmpty)
						{
							jnsn.a = this.a;
							rectangle2.Width = 0;
						}
					}
				}
				else
				{
					jnsn.a = LayoutItemType.CellColumnButton;
				}
				this.a[num2] = jnsn;
				num2--;
			}
			if (flag2)
			{
				JNSN jnsn = this.a(ref rectangle2, A_1, ButtonStyle.DownArrow, null, global::a.a(""), A_4, A_3, A_5);
				jnsn.a = LayoutItemType.CellDropDownButton;
				this.a[num2] = jnsn;
				num2--;
			}
			if (flag3)
			{
				JNSN jnsn2 = this.a(ref rectangle2, A_1, ButtonStyle.Ellipsis, null, global::a.a(""), A_4, A_3, A_5);
				jnsn2.a = LayoutItemType.CellUpDownBackground;
				this.a[num2] = jnsn2;
				num2--;
				Rectangle rect = jnsn2.a;
				rect.Height /= 2;
				JNSN jnsn = new JNSN(LayoutItemType.CellUpButton, this.a, this.a, rect);
				this.a[num2] = jnsn;
				num2--;
				rect = Rectangle.FromLTRB(jnsn2.a.X, rect.Bottom, jnsn2.a.Right, jnsn2.a.Bottom);
				jnsn = new JNSN(LayoutItemType.CellDownButton, this.a, this.a, rect);
				this.a[num2] = jnsn;
				num2--;
			}
			if (flag4)
			{
				JNSN jnsn = this.b(ref rectangle2);
				jnsn.a = this.a;
				this.a[num2] = jnsn;
				num2--;
			}
			if (flag5)
			{
				JNSN jnsn = this.a(ref rectangle2);
				this.a[num2] = jnsn;
				num2--;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00047F48 File Offset: 0x00046148
		private JNSN a(ref Rectangle A_1)
		{
			Rectangle rect = A_1;
			rect.X++;
			rect.Width = 15;
			return new JNSN(LayoutItemType.RowSelector, this.a, null, rect)
			{
				e = this.e
			};
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00047F94 File Offset: 0x00046194
		private JNSN b(ref Rectangle A_1)
		{
			Rectangle rect = A_1;
			rect.X -= this.a.Table.c();
			rect.Width = this.a.Table.c();
			return new JNSN(LayoutItemType.SelfReferencingExpandBox, this.a, null, rect)
			{
				e = this.e
			};
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00047FFC File Offset: 0x000461FC
		private JNSN a(ref Rectangle A_1, JNSDD A_2, ButtonStyle A_3, Image A_4, string A_5, Font A_6, Graphics A_7, bool A_8)
		{
			int num = SystemInformation.VerticalScrollBarWidth;
			if (A_3 == ButtonStyle.ButtonCell)
			{
				num = A_1.Width - 2;
			}
			else if (A_3 == ButtonStyle.Image && A_4 != null)
			{
				num = A_4.Width + 4;
			}
			else if (A_3 == ButtonStyle.TextButton && A_5.Length > 0 && A_7 != null && A_6 != null)
			{
				JNSCC jnscc = new JNSCC(A_8);
				jnscc.a(StringAlignment.Center);
				jnscc.b(StringAlignment.Center);
				num = (int)jnscc.a(A_7, A_5, A_6, 0).Width;
				num += 6;
			}
			else if (A_2.a())
			{
				num = 13;
			}
			int width = A_1.Width;
			if (num > width)
			{
				num = width;
			}
			Rectangle rect = new Rectangle(A_1.Right - num - 1, A_1.Y + 1, num, A_1.Height - 2);
			if (this.g())
			{
				rect.Height--;
			}
			A_1.Width -= num;
			JNSN jnsn = new JNSN(LayoutItemType.CellColumnButton, this.a, this.a, rect);
			jnsn.e = this.e;
			if (A_3 == ButtonStyle.ButtonCell)
			{
				jnsn.a = this;
			}
			return jnsn;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0004810C File Offset: 0x0004630C
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00048114 File Offset: 0x00046314
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0004811C File Offset: 0x0004631C
		internal void a(Size A_1)
		{
			this.a = A_1;
			this.b = true;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0004812C File Offset: 0x0004632C
		internal static JNSN a()
		{
			return new JNSN(LayoutItemType.EmptyItem, null, null);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00048138 File Offset: 0x00046338
		internal bool b()
		{
			LayoutItemType layoutItemType = this.a;
			switch (layoutItemType)
			{
			case LayoutItemType.GroupByBoxHeader:
			case LayoutItemType.ColumnHeader:
				break;
			default:
				if (layoutItemType != LayoutItemType.ColumnSetHeader)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00048164 File Offset: 0x00046364
		internal bool a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			bool a_ = false;
			bool a_2 = false;
			if (JNSCW.a(this.a.CheckBoxTrueValue, this.a()))
			{
				a_ = true;
			}
			else if (JNSCW.a(this.a.CheckBoxNullValue, this.a()))
			{
				a_2 = true;
			}
			if (!A_3)
			{
				int width = 13;
				int num = 13;
				A_2 = new Rectangle(A_2.Left + 1, A_2.Top + (A_2.Height - num) / 2, width, num);
			}
			return JNSEF.b(A_1, A_2, this.c, this.d, a_2, a_);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000481F0 File Offset: 0x000463F0
		internal bool a(JNSO A_1)
		{
			if (this.d())
			{
				return true;
			}
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.GroupExpandBox)
			{
				switch (layoutItemType)
				{
				case LayoutItemType.Cell:
					goto IL_A8;
				case LayoutItemType.PreviewRow:
				case LayoutItemType.GroupByBoxInfo:
					return false;
				case LayoutItemType.GroupByBoxHeader:
				case LayoutItemType.ColumnHeader:
					break;
				default:
					if (layoutItemType != LayoutItemType.GroupExpandBox)
					{
						return false;
					}
					return A_1.e().b || A_1.e().a();
				}
			}
			else
			{
				switch (layoutItemType)
				{
				case LayoutItemType.ColumnSetHeader:
					break;
				case LayoutItemType.CardCaption:
				case LayoutItemType.CardHeader:
					return false;
				case LayoutItemType.CardCell:
					goto IL_A8;
				case LayoutItemType.CardExpandBox:
					return true;
				default:
					if (layoutItemType != LayoutItemType.CardSelector && layoutItemType != LayoutItemType.RowSelector)
					{
						return false;
					}
					return A_1.g().b;
				}
			}
			return A_1.e().b || A_1.e().a();
			IL_A8:
			return (A_1.e().b || A_1.e().a()) && (this.a != null && (this.a.ColumnType == ColumnType.CheckBox || this.a.ColumnType == ColumnType.Link));
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000482EC File Offset: 0x000464EC
		public JanusRow a()
		{
			return this.a;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000482F4 File Offset: 0x000464F4
		public void a(JanusRow A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00048306 File Offset: 0x00046506
		internal void a(GridEXColumn A_1)
		{
			this.b = A_1.LeftMargin;
			this.c = A_1.TopMargin;
			this.d = A_1.RightMargin;
			this.e = A_1.BottomMargin;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00048338 File Offset: 0x00046538
		internal bool c()
		{
			switch (this.a)
			{
			case LayoutItemType.CellDropDownButton:
			case LayoutItemType.CellUpButton:
			case LayoutItemType.CellDownButton:
			case LayoutItemType.FilterClearButton:
			case LayoutItemType.FilterRowDropDown:
				return true;
			}
			return false;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00048374 File Offset: 0x00046574
		internal bool d()
		{
			switch (this.a)
			{
			case LayoutItemType.CellColumnButton:
			case LayoutItemType.CellDropDownButton:
			case LayoutItemType.CellUpButton:
			case LayoutItemType.CellDownButton:
			case LayoutItemType.CellUpDownBackground:
			case LayoutItemType.FilterClearButton:
			case LayoutItemType.FilterRowDropDown:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x000483B4 File Offset: 0x000465B4
		internal JNSCC a(GridEXFormatStyle A_1, bool A_2)
		{
			LayoutItemType layoutItemType = this.a;
			switch (layoutItemType)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.GroupTotalCell:
				break;
			case LayoutItemType.PreviewRow:
			{
				JNSCC jnscc = JNSDI.a(A_1, A_2);
				jnscc.b(StringAlignment.Near);
				jnscc.b(true);
				return jnscc;
			}
			case LayoutItemType.GroupByBoxInfo:
			case LayoutItemType.GroupHeaderRow:
				goto IL_143;
			case LayoutItemType.GroupByBoxHeader:
				if (this.a != null)
				{
					return this.a.b(A_1, A_2);
				}
				goto IL_143;
			case LayoutItemType.ColumnHeader:
				if (this.a != null)
				{
					return this.a.b(A_1, A_2);
				}
				goto IL_143;
			default:
				switch (layoutItemType)
				{
				case LayoutItemType.ColumnSetHeader:
					if (this.a != null)
					{
						return this.a.a(A_1, A_2);
					}
					goto IL_143;
				case LayoutItemType.CardCaption:
					goto IL_143;
				case LayoutItemType.CardHeader:
				{
					JNSCC jnscc = this.a.a(A_1, this.a.HeaderAlignment, A_2);
					if ((this.a.WordWrap || this.a.ColumnType == ColumnType.BoundImage) && A_1.LineAlignment == TextAlignment.Empty)
					{
						jnscc.b(StringAlignment.Near);
					}
					return jnscc;
				}
				case LayoutItemType.CardCell:
					break;
				default:
					switch (layoutItemType)
					{
					case LayoutItemType.TableHeader:
						return JNSDI.a(A_1, A_2);
					case LayoutItemType.GroupByBoxTableHeader:
					{
						JNSCC jnscc = JNSDI.a(A_1, A_2);
						jnscc.b(false);
						jnscc.a(StringAlignment.Near);
						jnscc.b(StringAlignment.Center);
						return jnscc;
					}
					default:
						goto IL_143;
					}
					break;
				}
				break;
			}
			if (this.a != null)
			{
				return this.a.a(A_1, A_2);
			}
			IL_143:
			return JNSDI.a(A_1, A_2);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0004850B File Offset: 0x0004670B
		internal Rectangle a()
		{
			if (!this.a.IsEmpty && this.a != null)
			{
				return this.a.GetItemRect(this.a);
			}
			return this.a;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0004853A File Offset: 0x0004673A
		internal Rectangle a(Rectangle A_1, bool A_2)
		{
			return this.c(A_1, A_2);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00048544 File Offset: 0x00046744
		internal Rectangle b(Rectangle A_1, bool A_2)
		{
			if (this.h())
			{
				if (A_2)
				{
					A_1.X++;
				}
				A_1.Width--;
			}
			if (this.g())
			{
				A_1.Height--;
			}
			return A_1;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00048594 File Offset: 0x00046794
		internal Rectangle c(Rectangle A_1, bool A_2)
		{
			Rectangle result;
			if (this.a == LayoutItemType.GroupHeaderRow)
			{
				result = Rectangle.Inflate(A_1, -1, -1);
			}
			else
			{
				int num = this.b;
				int num2 = this.c;
				int num3 = this.d;
				int num4 = this.e;
				if (this.a == LayoutItemType.Cell || this.a == LayoutItemType.CardCell || this.a == LayoutItemType.FilterRowCell)
				{
					if (this.h())
					{
						if (A_2)
						{
							A_1.X++;
						}
						A_1.Width--;
					}
					if (this.g())
					{
						A_1.Height--;
					}
					A_1.Inflate(-1, -1);
					if (num != 0)
					{
						num--;
					}
					if (num2 != 0)
					{
						num2--;
					}
					if (num3 != 0)
					{
						num3--;
					}
					if (num4 != 0)
					{
						num4--;
					}
					if (this.a != null)
					{
						int num5 = 0;
						foreach (JNSN jnsn in this.a)
						{
							if (jnsn.f && jnsn.a != LayoutItemType.SelfReferencingExpandBox && jnsn.a != LayoutItemType.RowSelector && jnsn.a != LayoutItemType.CellUpButton && jnsn.a != LayoutItemType.CellDownButton)
							{
								num5 += jnsn.a.Width;
							}
						}
						num3 += num5;
					}
				}
				if (A_2)
				{
					result = new Rectangle(A_1.X + num3, A_1.Y + num2, A_1.Width - (num + num3), A_1.Height - (num2 + num4));
				}
				else
				{
					result = new Rectangle(A_1.X + num, A_1.Y + num2, A_1.Width - (num + num3), A_1.Height - (num2 + num4));
				}
			}
			if (result.Width < 0 || result.Height < 0)
			{
				result.Width = 0;
				result.Height = 0;
			}
			return result;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00048760 File Offset: 0x00046960
		internal object a()
		{
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.CardCell)
			{
				switch (layoutItemType)
				{
				case LayoutItemType.Cell:
					if (this.a.GridEXRow != null && this.a != null)
					{
						if (!this.a.ActAsSelector)
						{
							return this.a.GridEXRow.Cells[this.a.Index].Value;
						}
						if (this.a.GridEX != null)
						{
							if (this.a.GridEX.RowCheckStateBehavior == RowCheckStateBehavior.CheckStateDependsOnChild)
							{
								return this.a.GridEXRow.CheckState;
							}
							return this.a.GridEXRow.IsChecked;
						}
					}
					return null;
				case LayoutItemType.PreviewRow:
					if (this.a.GridEXRow != null)
					{
						return this.a.GridEXRow.PreviewRowText;
					}
					return null;
				case LayoutItemType.GroupByBoxInfo:
				case LayoutItemType.GroupByBoxHeader:
				case LayoutItemType.GroupHeaderRow:
					goto IL_2F5;
				case LayoutItemType.ColumnHeader:
					if (this.a != null && this.a.ActAsSelector && this.a.UseHeaderSelector)
					{
						if (this.a != null && this.a.Table != null && this.a.Table.GridEX != null)
						{
							GridEX gridEX = this.a.Table.GridEX;
							if (this.a() != null)
							{
								JanusTableRow janusTableRow = JNSEE.a(this.a);
								return JNSDA.a(janusTableRow.CheckedState);
							}
							if (gridEX.aQ().RootRow != null)
							{
								return JNSDA.a(gridEX.aQ().RootRow.CheckedState);
							}
						}
						return false;
					}
					return null;
				case LayoutItemType.TotalRowCell:
				case LayoutItemType.GroupTotalCell:
					break;
				default:
					if (layoutItemType != LayoutItemType.CardCell)
					{
						goto IL_2F5;
					}
					break;
				}
			}
			else if (layoutItemType != LayoutItemType.FilterRowCell && layoutItemType != LayoutItemType.CardSelector)
			{
				if (layoutItemType != LayoutItemType.RowSelector)
				{
					goto IL_2F5;
				}
				JNSM jnsm = this.a as JNSM;
				if (jnsm != null && jnsm.a == LayoutRowType.ColumnHeader)
				{
					if (this.a != null && this.a.Table != null && this.a.Table.GridEX != null)
					{
						GridEX gridEX2 = this.a.Table.GridEX;
						if (this.a() != null)
						{
							JanusTableRow janusTableRow2 = JNSEE.a(this.a);
							return JNSDA.a(janusTableRow2.CheckedState);
						}
						if (gridEX2.aQ().RootRow != null)
						{
							return JNSDA.a(gridEX2.aQ().RootRow.CheckedState);
						}
					}
					return false;
				}
				if (this.a.GridEXRow != null && this.a.GridEXRow.a() != null)
				{
					return this.a.GridEXRow.CheckState;
				}
				return RowCheckState.Unchecked;
			}
			if (this.a.GridEXRow != null && this.a != null)
			{
				return this.a.GridEXRow.Cells[this.a.Index].Value;
			}
			return null;
			IL_2F5:
			return null;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00048A64 File Offset: 0x00046C64
		internal string a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			if (this.a == LayoutItemType.ColumnHeader || this.a == LayoutItemType.CardHeader || this.a == LayoutItemType.GroupByBoxHeader)
			{
				if (this.a != null)
				{
					return this.a.HeaderImageKey;
				}
				return global::a.a("");
			}
			else
			{
				if (this.a == LayoutItemType.ColumnSetHeader)
				{
					return this.a.HeaderImageKey;
				}
				if (this.a == LayoutItemType.TableHeader || this.a == LayoutItemType.GroupByBoxTableHeader)
				{
					return this.a().ImageKey;
				}
				if (this.a.GridEXRow != null)
				{
					if (this.a == LayoutItemType.RowHeader)
					{
						return this.a.GridEXRow.RowHeaderImageKey;
					}
					if (this.a.GridEXRow.RowType == RowType.Record && this.a.GridEXRow.DataRow == null)
					{
						return global::a.a("");
					}
					if (this.a != null)
					{
						return this.a.GridEXRow.Cells[this.a.Index].ImageKey;
					}
				}
				return global::a.a("");
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00048B84 File Offset: 0x00046D84
		public int a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			if (this.a == LayoutItemType.ColumnHeader || this.a == LayoutItemType.CardHeader || this.a == LayoutItemType.GroupByBoxHeader)
			{
				if (this.a != null)
				{
					return this.a.HeaderImageIndex;
				}
				return -1;
			}
			else
			{
				if (this.a == LayoutItemType.ColumnSetHeader)
				{
					return this.a.HeaderImageIndex;
				}
				if (this.a == LayoutItemType.TableHeader || this.a == LayoutItemType.GroupByBoxTableHeader)
				{
					return this.a().ImageIndex;
				}
				if (this.a.GridEXRow != null)
				{
					if (this.a == LayoutItemType.RowHeader)
					{
						return this.a.GridEXRow.RowHeaderImageIndex;
					}
					if (this.a.GridEXRow.RowType == RowType.Record && this.a.GridEXRow.DataRow == null)
					{
						return -1;
					}
					if (this.a != null)
					{
						return this.a.GridEXRow.Cells[this.a.Index].ImageIndex;
					}
				}
				return -1;
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00048C89 File Offset: 0x00046E89
		internal GridEXCell a()
		{
			if (this.a.GridEXRow != null && this.a != null)
			{
				return this.a.GridEXRow.Cells[this.a.Index];
			}
			return null;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00048CC4 File Offset: 0x00046EC4
		internal string b()
		{
			if (this.a == LayoutItemType.FilterRowDropDown)
			{
				return JNSN.a(this.a.GridEX, this.a.FilterRowComparison);
			}
			if (this.a == LayoutItemType.CellColumnButton && this.a != null && this.a.ButtonStyle == ButtonStyle.ButtonCell && this.a.ButtonText.Length > 0)
			{
				return this.a.ButtonText;
			}
			if (this.a != null)
			{
				return this.a.b();
			}
			LayoutItemType layoutItemType = this.a;
			switch (layoutItemType)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.GroupTotalCell:
			case LayoutItemType.CardCell:
			case LayoutItemType.FilterRowCell:
			{
				if (this.a is JNSM)
				{
					JNSM jnsm = (JNSM)this.a;
					if (jnsm.a == LayoutRowType.EmptyRow)
					{
						return global::a.a("");
					}
				}
				GridEXCell gridEXCell = this.a();
				if (gridEXCell != null && this.a.ColumnType != ColumnType.Image)
				{
					return gridEXCell.Text;
				}
				break;
			}
			case LayoutItemType.PreviewRow:
				if (this.a.GridEXRow != null)
				{
					return this.a.GridEXRow.PreviewRowText;
				}
				break;
			case LayoutItemType.GroupByBoxInfo:
				if (this.a != null)
				{
					return this.a.Table.GridEX.BuiltInTexts[GridEXBuiltInText.GroupByBoxInfo];
				}
				break;
			case LayoutItemType.GroupByBoxHeader:
				if (this.a != null)
				{
					return this.a.HeaderCaption;
				}
				break;
			case LayoutItemType.ColumnHeader:
			case LayoutItemType.CardHeader:
				if (this.a != null)
				{
					if (this.a.ActAsSelector && this.a.UseHeaderSelector)
					{
						return global::a.a("");
					}
					return this.a.Caption;
				}
				break;
			case LayoutItemType.GroupHeaderRow:
				return this.a.GridEXRow.GroupCaption;
			case LayoutItemType.RowHeader:
				if (this.a != null && this.a.GridEXRow != null)
				{
					return this.a.GridEXRow.RowHeaderText;
				}
				return global::a.a("");
			case LayoutItemType.ExpandBox:
			case LayoutItemType.GroupExpandBox:
			case LayoutItemType.GroupIndent:
			case LayoutItemType.Connector:
			case LayoutItemType.GroupByBoxConnector:
			case LayoutItemType.NewRowSeparator:
			case LayoutItemType.TotalRowSeparator:
			case LayoutItemType.CardExpandBox:
			case LayoutItemType.EmptyItem:
			case LayoutItemType.EmptyHeader:
			case LayoutItemType.EmptyCell:
			case LayoutItemType.CardSelector:
			case LayoutItemType.GroupByBoxBackground:
				break;
			case LayoutItemType.ColumnSetHeader:
				if (this.a != null)
				{
					return this.a.Caption;
				}
				break;
			case LayoutItemType.CardCaption:
				if (this.a.GridEXRow != null)
				{
					return this.a.GridEXRow.CardCaptionText;
				}
				break;
			case LayoutItemType.TableHeader:
			case LayoutItemType.GroupByBoxTableHeader:
				return this.a().Caption;
			case LayoutItemType.CellColumnButton:
				if (this.a != null)
				{
					return this.a.ButtonText;
				}
				return global::a.a("");
			default:
				if (layoutItemType == LayoutItemType.GroupHeaderCell)
				{
					if (this.a.GridEXRow != null && this.a != null)
					{
						return this.a.GridEXRow.Cells[this.a.Index].Text;
					}
					return global::a.a("");
				}
				break;
			}
			return global::a.a("");
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00048FB0 File Offset: 0x000471B0
		private Image a()
		{
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.GroupTotalCell)
			{
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.ColumnHeader:
						goto IL_85;
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.GroupTotalCell:
						break;
					case LayoutItemType.GroupHeaderRow:
						goto IL_91;
					default:
						goto IL_91;
					}
				}
			}
			else
			{
				switch (layoutItemType)
				{
				case LayoutItemType.CardCaption:
					return this.a;
				case LayoutItemType.CardHeader:
					goto IL_85;
				case LayoutItemType.CardCell:
					break;
				default:
					if (layoutItemType != LayoutItemType.FilterRowCell)
					{
						goto IL_91;
					}
					break;
				}
			}
			if (this.a.GridEXRow != null && this.a != null)
			{
				return this.a.GridEXRow.Cells[this.a.Index].Image;
			}
			goto IL_91;
			IL_85:
			return this.a.HeaderImage;
			IL_91:
			return null;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0004904F File Offset: 0x0004724F
		internal bool e()
		{
			return (this.a == LayoutItemType.CardCell || this.a == LayoutItemType.CardHeader) && (this.a & BorderFlags.Left) != BorderFlags.None;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00049078 File Offset: 0x00047278
		internal bool f()
		{
			if (this.a is JNSM)
			{
				JNSM jnsm = (JNSM)this.a;
				if (jnsm.a && this.a.Y == 0)
				{
					LayoutItemType layoutItemType = this.a;
					switch (layoutItemType)
					{
					case LayoutItemType.Cell:
						break;
					case LayoutItemType.PreviewRow:
					case LayoutItemType.GroupByBoxInfo:
					case LayoutItemType.GroupByBoxHeader:
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.ExpandBox:
						return false;
					case LayoutItemType.ColumnHeader:
					case LayoutItemType.RowHeader:
						return true;
					case LayoutItemType.GroupHeaderRow:
					case LayoutItemType.GroupTotalCell:
					case LayoutItemType.GroupExpandBox:
						return this.a().a() == GridLines.Both || this.a().a() == GridLines.Horizontal;
					default:
						switch (layoutItemType)
						{
						case LayoutItemType.TotalRowSeparator:
						case LayoutItemType.ColumnSetHeader:
							return true;
						default:
							switch (layoutItemType)
							{
							case LayoutItemType.EmptyHeader:
							case LayoutItemType.TableHeader:
								return true;
							case LayoutItemType.EmptyCell:
								break;
							case LayoutItemType.FilterRowCell:
								return false;
							default:
								return false;
							}
							break;
						}
						break;
					}
					return this.a().a() == GridLines.RowOutline || this.g();
				}
			}
			else if (this.a == LayoutItemType.CardCell || this.a == LayoutItemType.CardHeader)
			{
				return (this.a & BorderFlags.Top) != BorderFlags.None;
			}
			return false;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00049180 File Offset: 0x00047380
		internal bool g()
		{
			LayoutItemType layoutItemType = this.a;
			GridLines gridLines;
			switch (layoutItemType)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.PreviewRow:
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.GroupHeaderRow:
				goto IL_D5;
			case LayoutItemType.GroupByBoxInfo:
			case LayoutItemType.GroupByBoxHeader:
			case LayoutItemType.ColumnHeader:
			case LayoutItemType.RowHeader:
				return false;
			case LayoutItemType.GroupTotalCell:
			case LayoutItemType.ExpandBox:
			case LayoutItemType.GroupIndent:
				break;
			case LayoutItemType.GroupExpandBox:
				if (!this.a.GridEXRow.Expanded)
				{
					gridLines = this.a().a();
					return gridLines == GridLines.Both || gridLines == GridLines.Horizontal || gridLines == GridLines.RowOutline;
				}
				return false;
			default:
				switch (layoutItemType)
				{
				case LayoutItemType.CardHeader:
				case LayoutItemType.CardCell:
					return (this.a & BorderFlags.Bottom) != BorderFlags.None;
				case LayoutItemType.CardExpandBox:
				case LayoutItemType.EmptyItem:
				case LayoutItemType.EmptyHeader:
					return false;
				case LayoutItemType.EmptyCell:
					break;
				case LayoutItemType.FilterRowCell:
					goto IL_D5;
				default:
					if (layoutItemType != LayoutItemType.SpaceRow)
					{
						return false;
					}
					break;
				}
				break;
			}
			if ((this.a & BorderFlags.Bottom) == BorderFlags.None)
			{
				return false;
			}
			gridLines = this.a().a();
			if (gridLines == GridLines.RowOutline)
			{
				JNSM jnsm = this.a as JNSM;
				return jnsm != null && this.a().Bottom == jnsm.a().Bottom;
			}
			return gridLines == GridLines.Both || gridLines == GridLines.Horizontal;
			IL_D5:
			if (!this.k)
			{
				return false;
			}
			gridLines = this.a().a();
			if (gridLines == GridLines.RowOutline)
			{
				JNSM jnsm2 = this.a as JNSM;
				return jnsm2 != null && this.a().Bottom == jnsm2.a().Bottom;
			}
			return gridLines == GridLines.Both || gridLines == GridLines.Horizontal;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x000492EC File Offset: 0x000474EC
		internal bool h()
		{
			LayoutItemType layoutItemType = this.a;
			GridLines gridLines;
			switch (layoutItemType)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.PreviewRow:
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.GroupHeaderRow:
			case LayoutItemType.ExpandBox:
				goto IL_D3;
			case LayoutItemType.GroupByBoxInfo:
			case LayoutItemType.GroupByBoxHeader:
			case LayoutItemType.ColumnHeader:
			case LayoutItemType.RowHeader:
			case LayoutItemType.GroupExpandBox:
				return false;
			case LayoutItemType.GroupTotalCell:
			case LayoutItemType.GroupIndent:
				break;
			case LayoutItemType.Connector:
				if (this.d == -1)
				{
					return false;
				}
				gridLines = this.a().a();
				return gridLines == GridLines.Both || gridLines == GridLines.Vertical || gridLines == GridLines.RowOutline;
			default:
				switch (layoutItemType)
				{
				case LayoutItemType.CardHeader:
				case LayoutItemType.CardCell:
					return (this.a & BorderFlags.Right) != BorderFlags.None;
				case LayoutItemType.CardExpandBox:
				case LayoutItemType.EmptyItem:
				case LayoutItemType.EmptyHeader:
					return false;
				case LayoutItemType.EmptyCell:
					break;
				case LayoutItemType.FilterRowCell:
					goto IL_D3;
				default:
					return false;
				}
				break;
			}
			if ((this.a & BorderFlags.Right) == BorderFlags.None)
			{
				return false;
			}
			gridLines = this.a().a();
			JNSM jnsm;
			if (gridLines == GridLines.RowOutline)
			{
				jnsm = (this.a as JNSM);
				return jnsm != null && this.a().Right == jnsm.a().Right;
			}
			return gridLines == GridLines.Both || gridLines == GridLines.Vertical;
			IL_D3:
			gridLines = this.a().a();
			if (gridLines != GridLines.RowOutline)
			{
				return gridLines == GridLines.Both || gridLines == GridLines.Vertical;
			}
			if (this.a == LayoutItemType.PreviewRow || this.a == LayoutItemType.ExpandBox)
			{
				return true;
			}
			jnsm = (this.a as JNSM);
			return jnsm != null && this.a().Right == jnsm.a().Right;
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00049458 File Offset: 0x00047658
		internal Image a(ImageList A_1)
		{
			if (this.a != null)
			{
				return this.a.b(A_1);
			}
			Image image = this.a();
			if (image == null && A_1 != null)
			{
				string text = this.a();
				int num = -1;
				if (text.Length > 0)
				{
					num = A_1.Images.IndexOfKey(text);
				}
				if (num == -1)
				{
					num = this.a();
				}
				else
				{
					num = this.a();
				}
				if (num >= 0 && num < A_1.Images.Count)
				{
					try
					{
						image = A_1.Images[num];
					}
					catch
					{
					}
				}
			}
			return image;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000494F0 File Offset: 0x000476F0
		internal Image b(ImageList A_1)
		{
			if (this.a != null)
			{
				return this.a.b(A_1);
			}
			return this.a();
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0004951A File Offset: 0x0004771A
		internal GridEXTable a()
		{
			return this.a.Table;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00049528 File Offset: 0x00047728
		internal bool a(bool A_1)
		{
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.GroupTotalCell)
			{
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.GroupTotalCell:
						break;
					case LayoutItemType.GroupHeaderRow:
						if (this.a != null && this.a.Column != null && this.a.Column.RightToLeft != RightToLeft.Inherit)
						{
							return this.a.Column.d();
						}
						return A_1;
					default:
						return A_1;
					}
				}
			}
			else if (layoutItemType != LayoutItemType.CardCell && layoutItemType != LayoutItemType.FilterRowCell)
			{
				return A_1;
			}
			if (this.a != null && this.a.RightToLeft != RightToLeft.Inherit)
			{
				return this.a.d();
			}
			return A_1;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x000495C0 File Offset: 0x000477C0
		internal bool a(GridEX A_1)
		{
			switch (this.a)
			{
			case LayoutItemType.Cell:
			case LayoutItemType.EmptyCell:
				return !(this.a is JNSM) || ((JNSM)this.a).a != LayoutRowType.EmptyRow;
			case LayoutItemType.PreviewRow:
			case LayoutItemType.TotalRowCell:
			case LayoutItemType.GroupHeaderRow:
			case LayoutItemType.GroupTotalCell:
			case LayoutItemType.CardCaption:
			case LayoutItemType.CardHeader:
			case LayoutItemType.CardCell:
			case LayoutItemType.CardExpandBox:
			case LayoutItemType.FilterRowCell:
			case LayoutItemType.CellColumnButton:
			case LayoutItemType.CellDropDownButton:
			case LayoutItemType.CellUpButton:
			case LayoutItemType.CellDownButton:
			case LayoutItemType.FilterClearButton:
			case LayoutItemType.FilterRowDropDown:
			case LayoutItemType.RowSelector:
				return true;
			case LayoutItemType.RowHeader:
				return !(this.a is JNSM) || (((JNSM)this.a).a != LayoutRowType.EmptyRow && ((JNSM)this.a).a != LayoutRowType.ColumnHeader);
			case LayoutItemType.ExpandBox:
			case LayoutItemType.GroupExpandBox:
			case LayoutItemType.SelfReferencingExpandBox:
				return A_1.SelectOnExpand;
			case LayoutItemType.GroupIndent:
				return this.a != null && this.a.Table == this.a();
			}
			return false;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0004970C File Offset: 0x0004790C
		internal bool i()
		{
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.RowHeader)
			{
				switch (layoutItemType)
				{
				case LayoutItemType.GroupByBoxHeader:
				case LayoutItemType.ColumnHeader:
					break;
				default:
					if (layoutItemType != LayoutItemType.RowHeader)
					{
						return false;
					}
					break;
				}
			}
			else
			{
				switch (layoutItemType)
				{
				case LayoutItemType.NewRowSeparator:
				case LayoutItemType.TotalRowSeparator:
				case LayoutItemType.ColumnSetHeader:
					break;
				default:
					if (layoutItemType != LayoutItemType.EmptyHeader && layoutItemType != LayoutItemType.TableHeader)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0004975C File Offset: 0x0004795C
		internal bool j()
		{
			LayoutItemType layoutItemType = this.a;
			if (layoutItemType <= LayoutItemType.GroupTotalCell)
			{
				if (layoutItemType != LayoutItemType.Cell)
				{
					switch (layoutItemType)
					{
					case LayoutItemType.TotalRowCell:
					case LayoutItemType.GroupTotalCell:
						break;
					case LayoutItemType.GroupHeaderRow:
						return false;
					default:
						return false;
					}
				}
			}
			else
			{
				switch (layoutItemType)
				{
				case LayoutItemType.CardHeader:
				case LayoutItemType.CardCell:
					break;
				default:
					if (layoutItemType != LayoutItemType.FilterRowCell && layoutItemType != LayoutItemType.CardSelector)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000497AC File Offset: 0x000479AC
		public void a()
		{
			this.a = null;
			this.a = null;
			this.a = null;
			this.a(null);
			this.a = null;
		}

		// Token: 0x040002E7 RID: 743
		internal object a;

		// Token: 0x040002E8 RID: 744
		private ButtonStyle a;

		// Token: 0x040002E9 RID: 745
		internal JNSN[] a;

		// Token: 0x040002EA RID: 746
		private bool a;

		// Token: 0x040002EB RID: 747
		internal JNSN a;

		// Token: 0x040002EC RID: 748
		private bool b;

		// Token: 0x040002ED RID: 749
		private Size a;

		// Token: 0x040002EE RID: 750
		internal bool c;

		// Token: 0x040002EF RID: 751
		internal bool d;

		// Token: 0x040002F0 RID: 752
		internal int a;

		// Token: 0x040002F1 RID: 753
		internal GridEXGroup a;

		// Token: 0x040002F2 RID: 754
		internal bool e = true;

		// Token: 0x040002F3 RID: 755
		internal BorderFlags a;

		// Token: 0x040002F4 RID: 756
		internal BorderFlags b;

		// Token: 0x040002F5 RID: 757
		internal JNSL a;

		// Token: 0x040002F6 RID: 758
		internal GridEXColumn a;

		// Token: 0x040002F7 RID: 759
		internal Rectangle a;

		// Token: 0x040002F8 RID: 760
		internal int b;

		// Token: 0x040002F9 RID: 761
		internal int c;

		// Token: 0x040002FA RID: 762
		internal int d;

		// Token: 0x040002FB RID: 763
		internal int e;

		// Token: 0x040002FC RID: 764
		internal bool f = true;

		// Token: 0x040002FD RID: 765
		internal bool g;

		// Token: 0x040002FE RID: 766
		internal bool h;

		// Token: 0x040002FF RID: 767
		internal Image a;

		// Token: 0x04000300 RID: 768
		internal LayoutItemType a;

		// Token: 0x04000301 RID: 769
		private JanusRow a;

		// Token: 0x04000302 RID: 770
		internal bool i = true;

		// Token: 0x04000303 RID: 771
		internal GridEXColumnSet a;

		// Token: 0x04000304 RID: 772
		internal bool j = true;

		// Token: 0x04000305 RID: 773
		internal bool k = true;
	}
}
