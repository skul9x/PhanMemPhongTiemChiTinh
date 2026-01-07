using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200002C RID: 44
	public class GridEXColumn : JanusFieldBase, IJanusXmlLayoutsSupport, IFormatStyleOwner
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0004D119 File Offset: 0x0004B319
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0004D121 File Offset: 0x0004B321
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0004D124 File Offset: 0x0004B324
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0004D128 File Offset: 0x0004B328
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.b = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛᒽᓘᓍᓊᓢᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(TriState), TriState.Empty);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛᒷᓘᓗᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(TriState), TriState.Empty);
			this.r = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓞᓝᓘᒬᓘᓖᓙᓕᓎᓝᓎ"), typeof(bool), true);
			if (!(bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓞᓗᓍ"), typeof(bool), true))
			{
				this.BoundMode = ColumnBoundMode.UnboundFetch;
			}
			else
			{
				this.BoundMode = (ColumnBoundMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓞᓗᓍᒶᓘᓍᓎ"), typeof(ColumnBoundMode), ColumnBoundMode.Bound);
			}
			base.BaseDataTypeCode = (TypeCode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒽᓢᓙᓎᒬᓘᓍᓎ"), typeof(TypeCode), TypeCode.Object);
			this.h = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), null);
			this.Caption = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), string.Empty);
			this.CompareIgnoreCase = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒲᓐᓗᓘᓛᓎᒬᓊᓜᓎ"), typeof(bool), true);
			this.CompareTarget = (ColumnCompareTarget)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒽᓊᓛᓐᓎᓝ"), typeof(ColumnCompareTarget), ColumnCompareTarget.Value);
			this.DataMember = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.a = (RightToLeft)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓒᓐᓑᓝᒽᓘᒵᓎᓏᓝ"), typeof(RightToLeft), RightToLeft.Inherit);
			this.ImageKey = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = (SortIndicator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓘᓛᓝᒲᓗᓍᓒᓌᓊᓝᓘᓛ"), typeof(SortIndicator), SortIndicator.Automatic);
			this.a = (CheckBoxAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(CheckBoxAlignment), CheckBoxAlignment.Default);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (CellButtonDisplayMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), typeof(CellButtonDisplayMode), CellButtonDisplayMode.CurrentCell);
			this.b = (CellButtonDisplayMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓍᓒᓝᒫᓞᓝᓝᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), typeof(CellButtonDisplayMode), CellButtonDisplayMode.EditingCell);
			this.a = (InvalidValueAction)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒿᓊᓕᓞᓎᒪᓌᓝᓒᓘᓗ"), typeof(InvalidValueAction), InvalidValueAction.Default);
			this.a = (CharacterCasing)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓊᓛᓊᓌᓝᓎᓛᒬᓊᓜᓒᓗᓐ"), typeof(CharacterCasing), CharacterCasing.Normal);
			this.a = (AggregateFunction)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), typeof(AggregateFunction), AggregateFunction.None);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), typeof(bool), true);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒰᓛᓘᓞᓙ"), typeof(bool), true);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒼᓒᓣᓎ"), typeof(bool), true);
			this.h = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒼᓘᓛᓝ"), typeof(bool), true);
			this.q = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓝᓝᓘᓖᒶᓊᓛᓐᓒᓗ"), typeof(int), 1);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓞᓗᓍᒲᓖᓊᓐᓎᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ButtonStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), typeof(ButtonStyle), ButtonStyle.NoButton);
			this.CardCaption = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗ"), typeof(bool), false);
			this.CardIcon = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓛᓍᒲᓌᓘᓗ"), typeof(bool), false);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓛᓍᒿᓒᓎᓠᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (CellToolTip)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), typeof(CellToolTip), CellToolTip.Default);
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), null);
			base.BaseDataTypeCode = (TypeCode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓊᒽᓢᓙᓎᒬᓘᓍᓎ"), typeof(TypeCode), TypeCode.Object);
			string text = global::a.a("");
			this.d = false;
			PropertyValue propertyValue = info[global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ")];
			if (propertyValue != null)
			{
				text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"), typeof(string), global::a.a("ᒷᒾᒵᒵ"));
				if (text == global::a.a("ᒷᒾᒵᒵ"))
				{
					this.d = null;
				}
				else
				{
					try
					{
						Type type = Type.GetType(text);
						this.d = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"), type, false);
					}
					catch
					{
					}
				}
			}
			this.b = null;
			propertyValue = info[global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒷᓞᓕᓕᒿᓊᓕᓞᓎ")];
			if (propertyValue != null)
			{
				text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒷᓞᓕᓕᒿᓊᓕᓞᓎ"), typeof(string), global::a.a("ᒷᒾᒵᒵ"));
				if (text == global::a.a("ᒷᒾᒵᒵ"))
				{
					this.b = null;
				}
				else
				{
					try
					{
						Type type = Type.GetType(text);
						this.b = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒷᓞᓕᓕᒿᓊᓕᓞᓎ"), type, null);
					}
					catch
					{
					}
				}
			}
			this.c = true;
			propertyValue = info[global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓞᓎᒿᓊᓕᓞᓎ")];
			if (propertyValue != null)
			{
				text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒽᓛᓞᓎᒿᓊᓕᓞᓎ"), typeof(string), global::a.a("ᒷᒾᒵᒵ"));
				if (text == global::a.a("ᒷᒾᒵᒵ"))
				{
					this.c = null;
				}
				else
				{
					try
					{
						Type type = Type.GetType(text);
						this.c = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓞᓎᒿᓊᓕᓞᓎ"), type, true);
					}
					catch
					{
					}
				}
			}
			this.e = DBNull.Value;
			propertyValue = info[global::a.a("ᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ")];
			if (propertyValue != null)
			{
				text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ"), typeof(string), global::a.a("ᒷᒾᒵᒵ"));
				if (text == global::a.a("ᒷᒾᒵᒵ"))
				{
					this.e = null;
				}
				else
				{
					try
					{
						Type type = Type.GetType(text);
						this.e = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ"), type, global::a.a(""));
					}
					catch
					{
					}
				}
			}
			this.m = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓒᒼᓝᓊᓝᓎ"), typeof(bool), false);
			this.ColumnType = (ColumnType)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒽᓢᓙᓎ"), typeof(ColumnType), ColumnType.Text);
			this.DefaultGroupFormatMode = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseDefault);
			this.DefaultGroupFormatString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), null);
			propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ")];
			if (propertyValue != null)
			{
				this.a = new ConditionOperator?((ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), typeof(ConditionOperator), ConditionOperator.Equal));
			}
			this.a = (FilterRowButtonStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), typeof(FilterRowButtonStyle), FilterRowButtonStyle.Default);
			this.a = (FilterConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), typeof(FilterConditionOperator), FilterConditionOperator.Default);
			this.DefaultGroupInterval = (GroupInterval)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(GroupInterval), GroupInterval.Value);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), typeof(string), null);
			this.a = (EditTarget)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓍᓒᓝᒽᓊᓛᓐᓎᓝ"), typeof(EditTarget), EditTarget.Value);
			this.a = (EditType)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓍᓒᓝᒽᓢᓙᓎ"), typeof(EditType), EditType.TextBox);
			this.FormatString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), string.Empty);
			this.GroupEmptyString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a("ᒑᓗᓘᓗᓎᒒ"));
			this.c = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.c = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.e = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), string.Empty);
			this.d = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓘᓘᓕᒽᓒᓙ"), typeof(string), string.Empty);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓒᓍᓎᓀᓑᓎᓗᒰᓛᓘᓞᓙᓎᓍ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.k = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓌᓕᓞᓍᓎᒵᓒᓝᓎᓛᓊᓕᓜ"), typeof(bool), true);
			this.InputMask = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓙᓞᓝᒶᓊᓜᓔ"), typeof(string), string.Empty);
			this.Key = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.n = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), typeof(int), 1);
			this.b = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.a = (char)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓜᓔᒹᓛᓘᓖᓙᓝ"), typeof(char), '_');
			this.b = (char)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓊᓜᓜᓠᓘᓛᓍᒬᓑᓊᓛ"), typeof(char), '\0');
			this.f = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓡᒵᓎᓗᓐᓝᓑ"), typeof(int), 0);
			this.h = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓡᒵᓒᓗᓎᓜ"), typeof(int), 1);
			this.g = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓒᓗᒵᓒᓗᓎᓜ"), typeof(int), 1);
			this.NullText = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓞᓕᓕᒽᓎᓡᓝ"), typeof(string), string.Empty);
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(int), -1);
			this.a = (ColumnPrintMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓒᓗᓝᒶᓘᓍᓎ"), typeof(ColumnPrintMode), ColumnPrintMode.PrintWhenVisible);
			this.p = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓒᓐᓑᓝᒶᓊᓛᓐᓒᓗ"), typeof(int), 1);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎ"), typeof(bool), true);
			this.a = (SelectableCells)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒬᓎᓕᓕᓜ"), typeof(SelectableCells), SelectableCells.RowCells | SelectableCells.NewRowCells | SelectableCells.FilterRowCells);
			this.l = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), typeof(bool), true);
			this.a = (TextAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(TextAlignment), TextAlignment.Empty);
			this.o = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓙᒶᓊᓛᓐᓒᓗ"), typeof(int), 1);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.g = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), typeof(bool), false);
			this.FormatMode = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseIFormattable);
			this.a = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseIFormattable);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), string.Empty);
			this.a = (Trimming)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓛᓒᓖᓖᓒᓗᓐ"), typeof(Trimming), Trimming.Ellipsis);
			this.a = (ColumnOwnerDrawnMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒶᓘᓍᓎ"), typeof(ColumnOwnerDrawnMode), ColumnOwnerDrawnMode.None);
			this.u = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓙᒭᓘᓠᓗᒶᓒᓗᓒᓖᓞᓖ"), typeof(int), 0);
			this.v = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓙᒭᓘᓠᓗᒶᓊᓡᓒᓖᓞᓖ"), typeof(int), 100);
			this.w = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓙᒭᓘᓠᓗᒲᓗᓌᓛᓎᓖᓎᓗᓝ"), typeof(int), 1);
			this.n = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓒᓖᓒᓝᒽᓘᒵᓒᓜᓝ"), typeof(bool), true);
			this.ActAsSelector = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓌᓝᒪᓜᒼᓎᓕᓎᓌᓝᓘᓛ"), typeof(bool), false);
			this.p = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓜᓎᒱᓎᓊᓍᓎᓛᒼᓎᓕᓎᓌᓝᓘᓛ"), typeof(bool), true);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			this.a = (ColumnAutoSizeMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓞᓝᓘᒼᓒᓣᓎᒶᓘᓍᓎ"), typeof(ColumnAutoSizeMode), ColumnAutoSizeMode.Default);
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), typeof(string), null);
			if (this.f != null)
			{
				if (this.f is string && (string)this.f == global::a.a("ᓤᒭᒫᒷᒾᒵᒵᓦ"))
				{
					this.f = DBNull.Value;
				}
				else
				{
					text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), typeof(string), null);
					if (text != null)
					{
						try
						{
							Type type = Type.GetType(text);
							this.f = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), type, null);
						}
						catch
						{
						}
					}
				}
			}
			if (this.a == null)
			{
				this.i = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓒᓍᓝᓑ"), typeof(int), 100);
			}
			this.HasValueList = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), typeof(bool), false);
			if (this.HasValueList)
			{
				info.DeserializeObject(global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.ValueList);
			}
			if (this.a == null)
			{
				this.k = -1;
				this.j = -1;
				this.l = -1;
				this.m = -1;
			}
			PropertyValue propertyValue2 = info[global::a.a("ᒬᓎᓕᓕᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.CellStyle = this.a(info, global::a.a("ᒬᓎᓕᓕᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.CellStyle);
			}
			propertyValue2 = info[global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.GroupRowStyle = this.a(info, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.GroupRowStyle);
			}
			propertyValue2 = info[global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ")];
			if (propertyValue2 == null)
			{
				this.HeaderStyle = this.a(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"));
			}
			else
			{
				propertyValue2.DeserializeObject(this.HeaderStyle);
			}
			this.MultipleValues = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜ"), typeof(bool), false);
			this.MultipleValueDataMember = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.q = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), typeof(bool), false);
			if (this.GridEX != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < this.GridEX.DropDowns.Count)
				{
					this.a = this.GridEX.DropDowns[num];
				}
			}
			if (this.b == -1)
			{
				this.b = this.Index;
			}
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.FilterEditType = (FilterEditType)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᒽᓢᓙᓎ"), typeof(FilterEditType), FilterEditType.SameAsEditType);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0004E6A4 File Offset: 0x0004C8A4
		private GridEXFormatStyle a(JanusLayoutReader A_1, string A_2)
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(A_1, A_2, typeof(int), -1);
				if (num >= 0 && num < gridEX.FormatStyles.Count)
				{
					return gridEX.FormatStyles[num];
				}
			}
			return null;
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0004E6F8 File Offset: 0x0004C8F8
		internal void a()
		{
			if (this.a >= 0 && this.a < this.Table.CustomGroups.Count)
			{
				this.a = this.Table.CustomGroups[this.a];
				this.a = -1;
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0004E74C File Offset: 0x0004C94C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.CompareIgnoreCase)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒲᓐᓗᓘᓛᓎᒬᓊᓜᓎ"), this.CompareIgnoreCase);
			}
			if (this.CompareTarget != ColumnCompareTarget.Value)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓙᓊᓛᓎᒽᓊᓛᓐᓎᓝ"), this.CompareTarget);
			}
			if (this.a != InvalidValueAction.Default)
			{
				info.AddValue(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒿᓊᓕᓞᓎᒪᓌᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != CellButtonDisplayMode.CurrentCell)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != CellButtonDisplayMode.EditingCell)
			{
				info.AddValue(global::a.a("ᒮᓍᓒᓝᒫᓞᓝᓝᓘᓗᒭᓒᓜᓙᓕᓊᓢᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != CharacterCasing.Normal)
			{
				info.AddValue(global::a.a("ᒬᓑᓊᓛᓊᓌᓝᓎᓛᒬᓊᓜᓒᓗᓐ"), this.a);
			}
			if (this.a != AggregateFunction.None)
			{
				info.AddValue(global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), this.a);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), this.c);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒰᓛᓘᓞᓙ"), this.a);
			}
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎ"), this.b);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒼᓒᓣᓎ"), this.b);
			}
			if (!this.h)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒼᓘᓛᓝ"), this.h);
			}
			if (this.q != 1)
			{
				info.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖᒶᓊᓛᓐᓒᓗ"), this.q);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒫᓘᓞᓗᓍᒲᓖᓊᓐᓎᒶᓊᓜᓔᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒽᓎᓡᓝ"), this.a);
			}
			if (this.h != null)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.h);
			}
			if (this.a != ButtonStyle.NoButton)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.Caption != string.Empty)
			{
				info.AddValue(global::a.a("ᒬᓊᓙᓝᓒᓘᓗ"), this.Caption);
			}
			if (this.i)
			{
				info.AddValue(global::a.a("ᒬᓊᓛᓍᒬᓊᓙᓝᓒᓘᓗ"), this.i);
			}
			if (this.j)
			{
				info.AddValue(global::a.a("ᒬᓊᓛᓍᒲᓌᓘᓗ"), this.j);
			}
			if (!this.e)
			{
				info.AddValue(global::a.a("ᒬᓊᓛᓍᒿᓒᓎᓠᒬᓊᓙᓝᓒᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.e);
			}
			if (this.a != CellToolTip.Default)
			{
				info.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙ"), this.a);
			}
			if (this.g != null)
			{
				info.AddValue(global::a.a("ᒬᓎᓕᓕᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.g);
			}
			if (this.a != CheckBoxAlignment.Default)
			{
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (base.BaseDataTypeCode != TypeCode.Object)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒽᓢᓙᓎᒬᓘᓍᓎ"), base.BaseDataTypeCode);
			}
			if (JNSDI.a(this.d, false, null, true) != 0)
			{
				if (this.d == null)
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"), global::a.a("ᒷᒾᒵᒵ"));
				}
				else
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"), this.d.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒯᓊᓕᓜᓎᒿᓊᓕᓞᓎ"), this.d);
			}
			if (JNSDI.a(this.b, null, null, true) != 0)
			{
				info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒷᓞᓕᓕᒿᓊᓕᓞᓎ"), this.b.GetType().FullName);
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒷᓞᓕᓕᒿᓊᓕᓞᓎ"), this.b);
			}
			if (this.m)
			{
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓒᒼᓝᓊᓝᓎ"), this.m);
			}
			if (JNSDI.a(this.c, true, null, true) != 0)
			{
				if (this.c == null)
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒽᓛᓞᓎᒿᓊᓕᓞᓎ"), global::a.a("ᒷᒾᒵᒵ"));
				}
				else
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒽᓛᓞᓎᒿᓊᓕᓞᓎ"), this.c.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒽᓛᓞᓎᒿᓊᓕᓞᓎ"), this.c);
			}
			if (this.e != DBNull.Value)
			{
				if (this.e == null)
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ"), global::a.a("ᒷᒾᒵᒵ"));
				}
				else
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ"), this.e.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐᒿᓊᓕᓞᓎ"), this.e);
			}
			if (this.BoundMode != ColumnBoundMode.Bound)
			{
				info.AddValue(global::a.a("ᒫᓘᓞᓗᓍᒶᓘᓍᓎ"), this.BoundMode);
			}
			if (this.SortIndicator != SortIndicator.Automatic)
			{
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒲᓗᓍᓒᓌᓊᓝᓘᓛ"), this.a);
			}
			if (this.ColumnType != ColumnType.Text)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒽᓢᓙᓎ"), this.ColumnType);
			}
			if (this.DataMember != string.Empty)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.DataMember);
			}
			if (this.ShouldSerializeDefaultGroupFormatMode())
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.DefaultGroupFormatMode);
			}
			if (this.ShouldSerializeDefaultGroupFormatString())
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), base.BaseGroupFormatString);
			}
			if (this.DefaultGroupInterval != GroupInterval.Value)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), this.DefaultGroupInterval);
			}
			if (this.d != null)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), this.d);
			}
			if (this.a != EditTarget.Value)
			{
				info.AddValue(global::a.a("ᒮᓍᓒᓝᒽᓊᓛᓐᓎᓝ"), this.a);
			}
			if (this.a != EditType.TextBox)
			{
				info.AddValue(global::a.a("ᒮᓍᓒᓝᒽᓢᓙᓎ"), this.a);
			}
			if (this.a != FilterEditType.SameAsEditType)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᒽᓢᓙᓎ"), this.a);
			}
			if (this.FormatString != string.Empty)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.FormatString);
			}
			if (this.GroupEmptyString != global::a.a("ᒑᓗᓘᓗᓎᒒ"))
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒮᓖᓙᓝᓢᒼᓝᓛᓒᓗᓐ"), this.GroupEmptyString);
			}
			if (this.c != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.c);
			}
			if (this.c != null)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ"), this.c);
			}
			if (this.e != -1)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.e);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.d != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.d);
			}
			if (this.f != string.Empty)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒽᓘᓘᓕᒽᓒᓙ"), this.f);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒱᓒᓍᓎᓀᓑᓎᓗᒰᓛᓘᓞᓙᓎᓍ"), this.a);
			}
			if (this.d != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.d);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.b);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (!this.k)
			{
				info.AddValue(global::a.a("ᒲᓗᓌᓕᓞᓍᓎᒵᓒᓝᓎᓛᓊᓕᓜ"), this.k);
			}
			if (this.InputMask != string.Empty)
			{
				info.AddValue(global::a.a("ᒲᓗᓙᓞᓝᒶᓊᓜᓔ"), this.InputMask);
			}
			if (this.Key != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
			}
			if (this.n != 1)
			{
				info.AddValue(global::a.a("ᒵᓎᓏᓝᒶᓊᓛᓐᓒᓗ"), this.n);
			}
			if (this.b != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒵᓒᓗᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.a != '_')
			{
				info.AddValue(global::a.a("ᒶᓊᓜᓔᒹᓛᓘᓖᓙᓝ"), this.a);
			}
			if (this.b != '\0')
			{
				info.AddValue(global::a.a("ᒹᓊᓜᓜᓠᓘᓛᓍᒬᓑᓊᓛ"), this.b);
			}
			if (this.f != 0)
			{
				info.AddValue(global::a.a("ᒶᓊᓡᒵᓎᓗᓐᓝᓑ"), this.f);
			}
			if (this.h != 1)
			{
				info.AddValue(global::a.a("ᒶᓊᓡᒵᓒᓗᓎᓜ"), this.h);
			}
			if (this.g != 1)
			{
				info.AddValue(global::a.a("ᒶᓒᓗᒵᓒᓗᓎᓜ"), this.g);
			}
			if (this.NullText != string.Empty)
			{
				info.AddValue(global::a.a("ᒷᓞᓕᓕᒽᓎᓡᓝ"), this.NullText);
			}
			if (this.a != ColumnPrintMode.PrintWhenVisible)
			{
				info.AddValue(global::a.a("ᒹᓛᓒᓗᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), this.b);
			}
			if (this.p != 1)
			{
				info.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒶᓊᓛᓐᓒᓗ"), this.p);
			}
			if (this.a != RightToLeft.Inherit)
			{
				info.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒽᓘᒵᓎᓏᓝ"), this.a);
			}
			if (this.a != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛᒷᓘᓗᓎᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
			if (this.b != TriState.Empty)
			{
				info.AddValue(global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛᒽᓘᓍᓊᓢᒫᓞᓝᓝᓘᓗᒿᓒᓜᓒᓋᓕᓎ"), this.b);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎ"), this.d);
			}
			if (this.a != (SelectableCells.RowCells | SelectableCells.NewRowCells | SelectableCells.FilterRowCells))
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓊᓋᓕᓎᒬᓎᓕᓕᓜ"), this.a);
			}
			if (!this.l)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓗᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ"), this.l);
			}
			if (this.a != TextAlignment.Empty)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.o != 1)
			{
				info.AddValue(global::a.a("ᒽᓘᓙᒶᓊᓛᓐᓒᓗ"), this.o);
			}
			if (!this.f)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.f);
			}
			if (this.i != 100)
			{
				info.AddValue(global::a.a("ᓀᓒᓍᓝᓑ"), this.i);
			}
			if (this.g)
			{
				info.AddValue(global::a.a("ᓀᓘᓛᓍᓀᓛᓊᓙ"), this.g);
			}
			if (this.FormatMode != FormatMode.UseIFormattable)
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.FormatMode);
			}
			if (this.a != FormatMode.UseIFormattable)
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.c != string.Empty)
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.c);
			}
			if (this.a != Trimming.Ellipsis)
			{
				info.AddValue(global::a.a("ᒽᓛᓒᓖᓖᓒᓗᓐ"), this.a);
			}
			if (this.a != ColumnOwnerDrawnMode.None)
			{
				info.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒶᓘᓍᓎ"), this.a);
			}
			if (this.w != 1)
			{
				info.AddValue(global::a.a("ᒾᓙᒭᓘᓠᓗᒲᓗᓌᓛᓎᓖᓎᓗᓝ"), this.w);
			}
			if (this.v != 100)
			{
				info.AddValue(global::a.a("ᒾᓙᒭᓘᓠᓗᒶᓊᓡᓒᓖᓞᓖ"), this.v);
			}
			if (this.u != 0)
			{
				info.AddValue(global::a.a("ᒾᓙᒭᓘᓠᓗᒶᓒᓗᓒᓖᓞᓖ"), this.u);
			}
			if (!this.n)
			{
				info.AddValue(global::a.a("ᒵᓒᓖᓒᓝᒽᓘᒵᓒᓜᓝ"), this.n);
			}
			if (this.o)
			{
				info.AddValue(global::a.a("ᒪᓌᓝᒪᓜᒼᓎᓕᓎᓌᓝᓘᓛ"), this.o);
			}
			if (!this.p)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒱᓎᓊᓍᓎᓛᒼᓎᓕᓎᓌᓝᓘᓛ"), this.p);
			}
			if (this.a is string)
			{
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (this.ShouldSerializeFilterRowComparison())
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), this.a);
			}
			if (this.a != FilterRowButtonStyle.Default)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒻᓘᓠᒫᓞᓝᓝᓘᓗᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != FilterConditionOperator.Default)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗ"), this.a);
			}
			if (this.f == DBNull.Value)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), global::a.a("ᓤᒭᒫᒷᒾᒵᒵᓦ"));
			}
			else if (this.f != null)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), this.f);
				if (!(this.f is string))
				{
					info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), this.f.GetType().FullName);
				}
			}
			if (this.HasValueList)
			{
				info.AddValue(global::a.a("ᒱᓊᓜᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.HasValueList);
			}
			if (this.ValueList != null && this.ValueList.Count > 0)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ"), this.ValueList);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒲᓗᓍᓎᓡ"), this.a.Index);
			}
			if (this.a != null)
			{
				if (this.a.a == this)
				{
					if (!this.a.b())
					{
						info.AddValue(global::a.a("ᒬᓎᓕᓕᒼᓝᓢᓕᓎ"), this.a);
					}
				}
				else if (this.GridEX != null)
				{
					int num = this.GridEX.FormatStyles.IndexOf(this.a);
					info.AddValue(global::a.a("ᒬᓎᓕᓕᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num);
				}
			}
			if (this.c != null)
			{
				if (this.c.a == this)
				{
					if (!this.c.b())
					{
						info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒼᓝᓢᓕᓎ"), this.c);
					}
				}
				else if (this.GridEX != null)
				{
					int num2 = this.GridEX.FormatStyles.IndexOf(this.c);
					info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num2);
				}
			}
			if (this.b != null)
			{
				if (this.b.a == this)
				{
					if (!this.b.b())
					{
						info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), this.b);
					}
				}
				else if (this.GridEX != null)
				{
					int num3 = this.GridEX.FormatStyles.IndexOf(this.b);
					info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num3);
				}
			}
			if (this.a != null && this.GridEX != null)
			{
				int num4 = this.GridEX.DropDowns.IndexOf(this.a);
				info.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒲᓗᓍᓎᓡ"), num4);
			}
			if (this.a != ColumnAutoSizeMode.Default)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒼᓒᓣᓎᒶᓘᓍᓎ"), this.a);
			}
			if (!this.r)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒬᓘᓖᓙᓕᓎᓝᓎ"), this.r);
			}
			if (this.BoundMode != ColumnBoundMode.Bound && this.DataTypeCode != TypeCode.Object)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓊᒽᓢᓙᓎᒬᓘᓍᓎ"), this.DataTypeCode);
			}
			if (this.MultipleValues)
			{
				info.AddValue(global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜ"), this.MultipleValues);
			}
			if (!string.IsNullOrEmpty(this.MultipleValueDataMember))
			{
				info.AddValue(global::a.a("ᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.MultipleValueDataMember);
			}
			if (this.q)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛ"), this.q);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0004F8DF File Offset: 0x0004DADF
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x0004F8E7 File Offset: 0x0004DAE7
		[Description("Determines which sort indicator appears in the header of the column.")]
		[DefaultValue(SortIndicator.Automatic)]
		public SortIndicator SortIndicator
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(SortIndicator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0004F91C File Offset: 0x0004DB1C
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x0004F924 File Offset: 0x0004DB24
		[DefaultValue(null)]
		[Description("The CustomGroup used to create the group when the column header is dropped in the Group By Box area.")]
		[TypeConverter(typeof(CustomGroupConverter))]
		[Editor(typeof(CustomGroupEditor), typeof(UITypeEditor))]
		public GridEXCustomGroup CustomGroup
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && this.Table != null && this.Table != value.a())
				{
					throw new ArgumentException(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓋᓎᓕᓘᓗᓐᓜᒗ"));
				}
				this.a = value;
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0004F958 File Offset: 0x0004DB58
		protected override JanusValueItemCollectionBase BaseGetFilterValueList()
		{
			if (this.a == ColumnType.CheckBox)
			{
				return new GridEXValueListItemCollection
				{
					{
						this.CheckBoxTrueValue,
						bool.TrueString
					},
					{
						this.CheckBoxFalseValue,
						bool.FalseString
					}
				};
			}
			if (this.a != null && this.a.ReplaceValues)
			{
				return this.a.a(this.CompareTarget == ColumnCompareTarget.Text);
			}
			return base.BaseGetFilterValueList();
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0004F9CC File Offset: 0x0004DBCC
		public GridEXColumn()
		{
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0004FB4C File Offset: 0x0004DD4C
		public GridEXColumn(string key)
		{
			base.BaseKey = key;
			base.BaseDisplayName = key;
			base.BaseDataMember = key;
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0004FCE0 File Offset: 0x0004DEE0
		public GridEXColumn(string dataMember, ColumnType columnType)
		{
			base.BaseKey = dataMember;
			base.BaseDisplayName = dataMember;
			base.BaseDataMember = dataMember;
			this.a = columnType;
			switch (columnType)
			{
			case ColumnType.Image:
			case ColumnType.BoundImage:
			case ColumnType.Link:
				this.a = EditType.NoEdit;
				return;
			case ColumnType.CheckBox:
				this.a = EditType.CheckBox;
				return;
			}
			this.a = EditType.TextBox;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0004FEB0 File Offset: 0x0004E0B0
		public GridEXColumn(string dataMember, ColumnType columnType, EditType editType)
		{
			base.BaseKey = dataMember;
			base.BaseDisplayName = dataMember;
			base.BaseDataMember = dataMember;
			this.a = columnType;
			this.a = editType;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00050050 File Offset: 0x0004E250
		protected override void SetDefaultFieldValues()
		{
			base.SetDefaultFieldValues();
			this.a = '_';
			this.b = '\0';
			this.k = -1;
			this.j = -1;
			this.l = -1;
			this.m = -1;
			this.i = 100;
			this.a = FilterEditType.SameAsEditType;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000500A0 File Offset: 0x0004E2A0
		protected override void InitializeDataColumnProperties(DataColumn column)
		{
			base.InitializeDataColumnProperties(column);
			if (column != null)
			{
				if (column.DefaultValue != DBNull.Value)
				{
					this.f = column.DefaultValue;
				}
				if (column.AllowDBNull)
				{
					this.e = DBNull.Value;
				}
				else if (column.DataType == typeof(string))
				{
					this.e = global::a.a("");
				}
				else
				{
					this.e = null;
				}
				if (column.MaxLength <= 0)
				{
					this.f = 0;
				}
				else
				{
					this.f = column.MaxLength;
				}
				if (column.ReadOnly)
				{
					this.a = EditType.NoEdit;
				}
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00050140 File Offset: 0x0004E340
		protected override void Initialize(PropertyDescriptor propertyDescriptor)
		{
			base.Initialize(propertyDescriptor);
			if (propertyDescriptor != null)
			{
				TypeCode dataTypeCode = base.GetDataTypeCode(propertyDescriptor.PropertyType);
				if (dataTypeCode == TypeCode.DateTime)
				{
					this.a = EditType.CalendarCombo;
					this.FormatString = global::a.a("ᓍ");
				}
				else if (dataTypeCode == TypeCode.Boolean)
				{
					this.a = ColumnType.CheckBox;
					this.a = EditType.CheckBox;
				}
				else if (typeof(Image).IsAssignableFrom(propertyDescriptor.PropertyType) || propertyDescriptor.PropertyType == typeof(byte[]))
				{
					this.a = ColumnType.BoundImage;
					this.a = EditType.NoEdit;
				}
				if (propertyDescriptor.IsReadOnly)
				{
					this.a = EditType.NoEdit;
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x000501DF File Offset: 0x0004E3DF
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x000501E7 File Offset: 0x0004E3E7
		[DefaultValue("")]
		[Description("The key used to identify an object in a collection.")]
		public string Key
		{
			get
			{
				return base.BaseKey;
			}
			set
			{
				base.BaseKey = value;
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000501F0 File Offset: 0x0004E3F0
		internal PropertyDescriptor a()
		{
			return base.BasePropertyDescriptor;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x000501F8 File Offset: 0x0004E3F8
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x00050200 File Offset: 0x0004E400
		[DefaultValue("")]
		[Description("The name of a property in the data source for which the column displays its data.")]
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		[Category("Data")]
		public string DataMember
		{
			get
			{
				return base.BaseDataMember;
			}
			set
			{
				base.BaseDataMember = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00050209 File Offset: 0x0004E409
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x00050211 File Offset: 0x0004E411
		[Description("Indicates whether the column can be grouped by the user.")]
		[DefaultValue(true)]
		[Category("Groups")]
		public bool AllowGroup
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

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0005021A File Offset: 0x0004E41A
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x00050222 File Offset: 0x0004E422
		[Description("Indicates whether the column can be sized by the user.")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool AllowSize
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0005022B File Offset: 0x0004E42B
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x00050245 File Offset: 0x0004E445
		[DefaultValue(true)]
		[Description("Indicates whether the column can be dragged by the user.")]
		[Category("Behavior")]
		public bool AllowDrag
		{
			get
			{
				return (!this.o || !this.p) && this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
				}
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00050257 File Offset: 0x0004E457
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x00050260 File Offset: 0x0004E460
		[DefaultValue(ButtonStyle.NoButton)]
		[Category("Button Style")]
		[Description("Determines which button style will be used in cells that belong to the column.")]
		public ButtonStyle ButtonStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.n();
					}
				}
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x000502AD File Offset: 0x0004E4AD
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x000502B8 File Offset: 0x0004E4B8
		[Description("Determines how buttons are displayed in the cells of this column.")]
		[Category("Button Style")]
		[DefaultValue(CellButtonDisplayMode.CurrentCell)]
		public CellButtonDisplayMode ButtonDisplayMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CellButtonDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.n();
					}
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00050305 File Offset: 0x0004E505
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x00050310 File Offset: 0x0004E510
		[DefaultValue(CellButtonDisplayMode.EditingCell)]
		[Description("Determines how buttons from the edit control are displayed in the cells of this column.")]
		[Category("Display")]
		public CellButtonDisplayMode EditButtonDisplayMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CellButtonDisplayMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					if (this.GridEX != null)
					{
						this.GridEX.n();
					}
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0005035D File Offset: 0x0004E55D
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x00050365 File Offset: 0x0004E565
		[Category("Button Style")]
		[Description("The text used in text buttons on cells that belong to the column.")]
		[DefaultValue("")]
		public string ButtonText
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a == ButtonStyle.TextButton)
					{
						this.c();
					}
				}
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00050394 File Offset: 0x0004E594
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0005039C File Offset: 0x0004E59C
		[Category("Button Style")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("The image used in image buttons on cells that belong to the column.")]
		public Image ButtonImage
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
					if (this.a == ButtonStyle.Image)
					{
						this.c();
					}
				}
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x000503BD File Offset: 0x0004E5BD
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x000503C5 File Offset: 0x0004E5C5
		[DefaultValue("")]
		[Category("Display")]
		[Description("The text displayed in the column's heading area.")]
		public string Caption
		{
			get
			{
				return base.BaseDisplayName;
			}
			set
			{
				base.BaseDisplayName = value;
				if (this.GridEX != null)
				{
					this.GridEX.V();
				}
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000503E1 File Offset: 0x0004E5E1
		protected override object CreateMultipleValueItem(object value)
		{
			if (this.GridEX != null)
			{
				return this.GridEX.a(this, value);
			}
			return null;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000503FA File Offset: 0x0004E5FA
		protected override void OnDisplayNameChanged()
		{
			this.c();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00050404 File Offset: 0x0004E604
		protected override Image BaseGetDisplayImage()
		{
			if (this.c != null)
			{
				return this.c;
			}
			if (this.GridEX != null)
			{
				ImageList imageList = this.GridEX.ag();
				if (imageList != null)
				{
					if (!string.IsNullOrEmpty(this.e) && imageList.Images.ContainsKey(this.e))
					{
						return imageList.Images[this.e];
					}
					if (this.e >= 0 && this.e < imageList.Images.Count)
					{
						return imageList.Images[this.e];
					}
				}
			}
			return null;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00050498 File Offset: 0x0004E698
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x000504B8 File Offset: 0x0004E6B8
		[Category("Appearance")]
		[Description("Format settings used to draw cells that belong to the column.")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle CellStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (this.a != value)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.a != null && this.a.a == this)
					{
						this.a.a = null;
					}
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00050540 File Offset: 0x0004E740
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x00050568 File Offset: 0x0004E768
		[Category("Layout")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Position
		{
			get
			{
				if (this.Table != null && this.Table.CellLayoutMode == CellLayoutMode.UseColumnSets)
				{
					return this.c;
				}
				return this.b;
			}
			set
			{
				if (this.a() == null)
				{
					throw new InvalidOperationException();
				}
				if (value < 0 || value > this.a().Count - 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					if (this.a() != null)
					{
						this.a().a(this.b);
						this.a().b(value);
					}
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000505D8 File Offset: 0x0004E7D8
		internal GridEXColumnCollection a()
		{
			return (GridEXColumnCollection)base.BaseParentCollection;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x000505E5 File Offset: 0x0004E7E5
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x000505F8 File Offset: 0x0004E7F8
		[DefaultValue(ColumnType.Text)]
		[Category("Display")]
		[Description("Determines how column contents are displayed.")]
		public ColumnType ColumnType
		{
			get
			{
				if (this.o)
				{
					return ColumnType.CheckBox;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ColumnType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.MultipleValues)
				{
					switch (value)
					{
					case ColumnType.CheckBox:
					case ColumnType.BoundImage:
					case ColumnType.Link:
						throw new ArgumentException(global::a.a("ᒬᓘᓕᓞᓖᓗᒽᓢᓙᓎᒉᒐ") + value.ToString() + global::a.a("ᒐᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒉᓌᓘᓕᓞᓖᓗᒗ"));
					}
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00050682 File Offset: 0x0004E882
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0005068A File Offset: 0x0004E88A
		[Description("Determines whether the column is bound to a list of values or a single value.")]
		[DefaultValue(false)]
		public bool MultipleValues
		{
			get
			{
				return base.BaseMultipleValues;
			}
			set
			{
				base.BaseMultipleValues = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x00050693 File Offset: 0x0004E893
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0005069B File Offset: 0x0004E89B
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Category("Display")]
		[Description("The image list index value of the image displayed by default on the cells that belong to the column.")]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		public int ImageIndex
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					if (this.d != -1)
					{
						this.ImageKey = global::a.a("");
					}
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x000506CC File Offset: 0x0004E8CC
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x000506D4 File Offset: 0x0004E8D4
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("The key of the image displayed by default on the cells that belong to the column.")]
		[Category("Display")]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		public string ImageKey
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					if (this.b.Length > 0)
					{
						this.d = -1;
					}
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00050720 File Offset: 0x0004E920
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x00050728 File Offset: 0x0004E928
		[Description("The Image displayed by default on the cells that belong to the column.")]
		[Category("Display")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public Image Image
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x00050740 File Offset: 0x0004E940
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x00050754 File Offset: 0x0004E954
		[Description("Determines how a column is edited by the user.")]
		[DefaultValue(EditType.TextBox)]
		[Category("Edit")]
		public EditType EditType
		{
			get
			{
				if (this.o)
				{
					return EditType.CheckBox;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(EditType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						if (this.GridEX.CurrentColumn == this && this.GridEX.EditMode == EditMode.EditOn)
						{
							this.GridEX.EditMode = EditMode.EditOff;
							this.GridEX.EditMode = EditMode.EditOn;
						}
						this.c();
					}
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x000507CF File Offset: 0x0004E9CF
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x000507D7 File Offset: 0x0004E9D7
		[Category("Display")]
		[DefaultValue("")]
		[Description("The format to use when rendering values.")]
		public string FormatString
		{
			get
			{
				return base.BaseFormatString;
			}
			set
			{
				if (value != this.FormatString)
				{
					base.BaseFormatString = value;
					this.b();
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x000507F4 File Offset: 0x0004E9F4
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x00050801 File Offset: 0x0004EA01
		[Category("Display")]
		[Description("Determines how values will be formatted.")]
		[DefaultValue(FormatMode.UseIFormattable)]
		public FormatMode FormatMode
		{
			get
			{
				return JNSDA.a(base.BaseFormatMode);
			}
			set
			{
				if (this.FormatMode != value)
				{
					base.BaseFormatMode = JNSDA.a(value);
					this.b();
				}
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00050820 File Offset: 0x0004EA20
		private void b()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.Refresh();
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0005083D File Offset: 0x0004EA3D
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x00050845 File Offset: 0x0004EA45
		[DefaultValue("")]
		[Description("Indicates the format to use when rendering values in total row cells.")]
		[Category("Column Totals")]
		public string TotalFormatString
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					if (this.GridEX != null)
					{
						this.GridEX.l(false);
					}
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00050870 File Offset: 0x0004EA70
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x00050878 File Offset: 0x0004EA78
		[Description("Determines how values will be formatted in total rows.")]
		[Category("Column Totals")]
		[DefaultValue(FormatMode.UseIFormattable)]
		public FormatMode TotalFormatMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FormatMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == FormatMode.UseDefault)
				{
					value = FormatMode.UseIFormattable;
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.l(false);
					}
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000508CC File Offset: 0x0004EACC
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x000508D4 File Offset: 0x0004EAD4
		[Description("The text displayed in a group row when the value grouped is an empty string or null.")]
		[DefaultValue("(none)")]
		[Category("Groups")]
		public string GroupEmptyString
		{
			get
			{
				return base.BaseGroupEmptyString;
			}
			set
			{
				base.BaseGroupEmptyString = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x000508DD File Offset: 0x0004EADD
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x000508E5 File Offset: 0x0004EAE5
		[Description("Indicates the format to use when rendering group row values.")]
		[Category("Groups")]
		public string DefaultGroupFormatString
		{
			get
			{
				return base.BaseGroupFormatString;
			}
			set
			{
				base.BaseGroupFormatString = value;
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000508EE File Offset: 0x0004EAEE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDefaultGroupFormatString()
		{
			return base.BaseShouldSerializeGroupFormatString();
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000508F6 File Offset: 0x0004EAF6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDefaultGroupFormatString()
		{
			base.BaseResetGroupFormatString();
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000508FE File Offset: 0x0004EAFE
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0005090B File Offset: 0x0004EB0B
		[Description("Determines how values will be formatted in total rows.")]
		[Category("Groups")]
		public FormatMode DefaultGroupFormatMode
		{
			get
			{
				return JNSDA.a(base.BaseGroupFormatMode);
			}
			set
			{
				base.BaseGroupFormatMode = JNSDA.a(value);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00050919 File Offset: 0x0004EB19
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDefaultGroupFormatMode()
		{
			return base.BaseShouldSerializeGroupFormatMode();
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00050921 File Offset: 0x0004EB21
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDefaultGroupFormatMode()
		{
			base.BaseResetGroupFormatMode();
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00050929 File Offset: 0x0004EB29
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x0005094F File Offset: 0x0004EB4F
		[Description("The text displayed in a group header row before the group row value.")]
		[Category("Groups")]
		[DefaultValue(null)]
		public string DefaultGroupPrefix
		{
			get
			{
				if (this.d == null)
				{
					return this.Caption + global::a.a("ᒣ");
				}
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
					this.d();
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0005096C File Offset: 0x0004EB6C
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00050974 File Offset: 0x0004EB74
		[Description("The key of the image displayed on the header.")]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		[DefaultValue("")]
		[Category("Display")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public string HeaderImageKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					if (this.e.Length > 0)
					{
						this.e = -1;
					}
					this.c();
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x000509C0 File Offset: 0x0004EBC0
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x000509C8 File Offset: 0x0004EBC8
		[Category("Display")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("The Image displayed on the header.")]
		[DefaultValue(null)]
		public Image HeaderImage
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x000509E0 File Offset: 0x0004EBE0
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x000509E8 File Offset: 0x0004EBE8
		[Description("The image list index value of the image displayed on the header.")]
		[Category("Display")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.GridEX.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		public int HeaderImageIndex
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value != this.e)
				{
					this.e = value;
					if (this.e != -1)
					{
						this.e = global::a.a("");
					}
					this.c();
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00050A19 File Offset: 0x0004EC19
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x00050A38 File Offset: 0x0004EC38
		[Category("Appearance")]
		[Description("Format settings used to draw the header of the column.")]
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		public GridEXFormatStyle HeaderStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.b)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.b != null && this.b.a == this)
					{
						this.b.a = null;
					}
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00050AC0 File Offset: 0x0004ECC0
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x00050AC8 File Offset: 0x0004ECC8
		[DefaultValue("")]
		[Description("The text displayed in a tool tip when users moves the mouse pointer over a column header.")]
		public string HeaderToolTip
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value != this.f)
				{
					this.f = value;
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00050ADF File Offset: 0x0004ECDF
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x00050AE7 File Offset: 0x0004ECE7
		[Description("Specifies the maximum number of characters allowed in the cells that belong to the column.")]
		[DefaultValue(0)]
		[Category("Edit")]
		public int MaxLength
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.f)
				{
					this.f = value;
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x00050B03 File Offset: 0x0004ED03
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x00050B0B File Offset: 0x0004ED0B
		[Category("Display")]
		[Description("Specifies the minimum number of lines that should be displayed in the cells that belong to the column.")]
		[DefaultValue(1)]
		public int MinLines
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.g)
				{
					this.g = value;
					this.c();
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00050B2D File Offset: 0x0004ED2D
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00050B35 File Offset: 0x0004ED35
		[Description("Specifies the maximum number of lines that should be displayed in the cells that belong to the column.")]
		[DefaultValue(1)]
		[Category("Display")]
		public int MaxLines
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.h)
				{
					this.h = value;
					this.c();
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x00050B57 File Offset: 0x0004ED57
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x00050B5F File Offset: 0x0004ED5F
		[DefaultValue(true)]
		[Description("Indicates whether the user can select cells that belong to the column.")]
		[Category("Behavior")]
		public bool Selectable
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00050B71 File Offset: 0x0004ED71
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x00050B79 File Offset: 0x0004ED79
		[DefaultValue(true)]
		[Description("Indicates whether the caption of the column will be displayed in the card body.")]
		[Category("Card View")]
		public bool CardViewCaptionVisible
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value != this.e)
				{
					this.e = value;
					this.c();
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00050B94 File Offset: 0x0004ED94
		[Browsable(false)]
		public Janus.Windows.GridEX.SortOrder SortOrder
		{
			get
			{
				if (this.Table != null)
				{
					foreach (object obj in this.Table.Groups)
					{
						GridEXGroup gridEXGroup = (GridEXGroup)obj;
						if (gridEXGroup.Column == this)
						{
							return gridEXGroup.SortOrder;
						}
					}
					foreach (object obj2 in this.Table.SortKeys)
					{
						GridEXSortKey gridEXSortKey = (GridEXSortKey)obj2;
						if (gridEXSortKey.Column == this)
						{
							return gridEXSortKey.SortOrder;
						}
					}
					return Janus.Windows.GridEX.SortOrder.Unsorted;
				}
				return Janus.Windows.GridEX.SortOrder.Unsorted;
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00050C70 File Offset: 0x0004EE70
		internal Janus.Windows.GridEX.SortOrder a()
		{
			return this.a;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00050C78 File Offset: 0x0004EE78
		internal void a(Janus.Windows.GridEX.SortOrder A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00050C81 File Offset: 0x0004EE81
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00050C89 File Offset: 0x0004EE89
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IComparer SortComparer
		{
			get
			{
				return base.BaseSortComparer;
			}
			set
			{
				base.BaseSortComparer = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00050C92 File Offset: 0x0004EE92
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00050C9A File Offset: 0x0004EE9A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IComparer GroupComparer
		{
			get
			{
				return base.BaseGroupComparer;
			}
			set
			{
				base.BaseGroupComparer = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00050CA3 File Offset: 0x0004EEA3
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00050CAB File Offset: 0x0004EEAB
		[TypeConverter("System.ComponentModel.StringConverter")]
		[DefaultValue(null)]
		[Description("User defined data to associate with the column.")]
		public object Tag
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

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00050CB4 File Offset: 0x0004EEB4
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00050CBC File Offset: 0x0004EEBC
		[DefaultValue(false)]
		[Description("Indicates whether the column shold have a ValueList.")]
		[Category("Combo Settings")]
		public bool HasValueList
		{
			get
			{
				return base.BaseHasValueList;
			}
			set
			{
				base.BaseHasValueList = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00050CC5 File Offset: 0x0004EEC5
		[Category("Combo Settings")]
		[Browsable(false)]
		[DefaultValue(null)]
		public GridEXValueListItemCollection ValueList
		{
			get
			{
				return (GridEXValueListItemCollection)base.BaseValueList;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00050CD2 File Offset: 0x0004EED2
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00050CDA File Offset: 0x0004EEDA
		[Browsable(false)]
		public GridEXValueListItemCollection EditValueList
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

		// Token: 0x060009CD RID: 2509 RVA: 0x00050CE3 File Offset: 0x0004EEE3
		internal bool a()
		{
			return (this.a == null || this.a.Visible || this.Table.CellLayoutMode != CellLayoutMode.UseColumnSets) && this.f;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00050D10 File Offset: 0x0004EF10
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00050D50 File Offset: 0x0004EF50
		[Category("Layout")]
		[DefaultValue(true)]
		[Description("Indicates whether the column is visible or hidden.")]
		public bool Visible
		{
			get
			{
				return (this.a == null || this.a.Visible || this.Table.CellLayoutMode != CellLayoutMode.UseColumnSets) && (!this.b() || this.Group == null) && this.f;
			}
			set
			{
				if (value != this.f)
				{
					if (this.GridEX != null)
					{
						bool flag = !this.GridEX.e(this);
						if (flag)
						{
							return;
						}
					}
					if (value && this.Table != null && this.GridEX != null && this.GridEX.ColumnAutoResize && this.Table.CellLayoutMode == CellLayoutMode.UseColumns)
					{
						this.Table.d = true;
						int a_ = this.GridEX.ClientRectangle.Width - this.Width;
						this.Table.a(a_);
					}
					this.f = value;
					if (this.a != null)
					{
						this.a.Width = -1;
					}
					this.e();
					this.c();
					if (this.a() != null)
					{
						this.a().a(this);
					}
					if (this.GridEX != null)
					{
						this.GridEX.f(this);
					}
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00050E34 File Offset: 0x0004F034
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00050E3C File Offset: 0x0004F03C
		[Category("Display")]
		[Description("Determines whether text in cells should be wrapped to the begining of the next line when necessary.")]
		[DefaultValue(false)]
		public bool WordWrap
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value != this.g)
				{
					this.g = value;
					this.c();
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00050E54 File Offset: 0x0004F054
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00050E5C File Offset: 0x0004F05C
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether a column should be sorted when the user clicks on its header.")]
		public bool AllowSort
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value != this.h)
				{
					this.h = value;
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00050E70 File Offset: 0x0004F070
		[Browsable(false)]
		public GridEX GridEX
		{
			get
			{
				GridEXColumnCollection gridEXColumnCollection = this.a();
				if (gridEXColumnCollection != null)
				{
					return gridEXColumnCollection.GridEX;
				}
				return null;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00050E8F File Offset: 0x0004F08F
		internal void c()
		{
			if (this.a() != null)
			{
				this.a().d();
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00050EA4 File Offset: 0x0004F0A4
		internal void d()
		{
			if (this.a() != null)
			{
				foreach (object obj in this.Table.Groups)
				{
					GridEXGroup gridEXGroup = (GridEXGroup)obj;
					if (gridEXGroup.Column == this)
					{
						this.c();
						break;
					}
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00050F14 File Offset: 0x0004F114
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x00050F1C File Offset: 0x0004F11C
		[Description("Specifies the width of the column in pixels.")]
		[Category("Layout")]
		[DefaultValue(100)]
		public int Width
		{
			get
			{
				return this.i;
			}
			set
			{
				if (value < 8)
				{
					value = 8;
				}
				if (value != this.i)
				{
					int num = value - this.i;
					if (this.a != null && this.Table.CellLayoutMode == CellLayoutMode.UseColumnSets)
					{
						int column = this.k + this.l - 1;
						if (this.a.GetColumnWidth(column) + num > 8)
						{
							this.a.SetColumnWidth(column, this.a.GetColumnWidth(column) + num);
						}
						else
						{
							num = this.a.GetColumnWidth(column) + num - 8;
							this.a.SetColumnWidth(column, 8);
							this.a.Width = this.a.Width + num;
						}
					}
					else
					{
						this.i = value;
					}
					this.e();
					this.c();
				}
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00050FE6 File Offset: 0x0004F1E6
		private void e()
		{
			if (this.GridEX != null && this.GridEX.ColumnAutoResize)
			{
				this.Table.d = true;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00051009 File Offset: 0x0004F209
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				if (this.a() == null)
				{
					return null;
				}
				return this.a().a();
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00051020 File Offset: 0x0004F220
		internal void a(GridEXColumnCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0005102C File Offset: 0x0004F22C
		internal object a(JanusRow A_1)
		{
			if (this.ColumnType == ColumnType.BoundImage)
			{
				object obj = base.BaseGetImageValue(A_1);
				return obj as Image;
			}
			return base.BaseGetValue(A_1);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00051058 File Offset: 0x0004F258
		internal object b(JanusRow A_1)
		{
			return base.BaseGetMultipleValuesList(A_1);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00051064 File Offset: 0x0004F264
		internal void a(JanusRow A_1, object A_2)
		{
			if (this.ColumnType == ColumnType.BoundImage && A_2 is Image)
			{
				Image image = (Image)A_2;
				image = JNSDI.a(image, this.BoundImageMaskColor);
				base.BaseSetImageValue(A_1, image);
				return;
			}
			base.BaseSetValue(A_1, A_2);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x000510A8 File Offset: 0x0004F2A8
		protected override string BaseGetText(JanusRow row)
		{
			if (row.ExternalData == null && this.GridEX != null)
			{
				GridEXRow gridEXRow = this.GridEX.c(row, false);
				row.ExternalData = gridEXRow;
				this.GridEX.a(gridEXRow, false);
				string text = gridEXRow.Cells[this.Index].Text;
				row.ExternalData = null;
				return text;
			}
			if (row.ExternalData is GridEXRow)
			{
				return ((GridEXRow)row.ExternalData).Cells[this.Index].Text;
			}
			return base.BaseGetText(row);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0005113C File Offset: 0x0004F33C
		protected override object GetUnboundValue(JanusRow row)
		{
			object obj = null;
			if (this.GridEX != null)
			{
				GridEXRow gridEXRow = this.GridEX.c(row, false);
				if (gridEXRow != null)
				{
					if (this.ActAsSelector)
					{
						return gridEXRow.IsChecked;
					}
					obj = gridEXRow.Cells[this.Index].Value;
				}
			}
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0005119C File Offset: 0x0004F39C
		protected override string FormatValue(object value, FormatMode formatMode, string formatString, string nullText)
		{
			if (this.a != null && this.a.ReplaceValues)
			{
				return this.a.a(value, this.NullText);
			}
			string text = base.FormatValue(value, formatMode, formatString, nullText);
			switch (this.a)
			{
			case CharacterCasing.Upper:
				return text.ToUpper();
			case CharacterCasing.Lower:
				return text.ToLower();
			default:
				return text;
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00051207 File Offset: 0x0004F407
		internal object a(object A_1)
		{
			return base.FormatValue(A_1);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00051210 File Offset: 0x0004F410
		internal string a(object A_1, bool A_2)
		{
			if (!JNSDI.a(A_1) && this.b != '\0')
			{
				return new string(this.b, JNSDI.a(A_1).Length);
			}
			string text = base.FormatValue(A_1);
			if (!A_2)
			{
				return text;
			}
			if (!this.g)
			{
				text = text.Replace(global::a.a("ᑶ"), global::a.a(""));
				text = text.Replace(global::a.a("ᑳ"), global::a.a("ᒉ"));
			}
			switch (this.a)
			{
			case CharacterCasing.Upper:
				return text.ToUpper();
			case CharacterCasing.Lower:
				return text.ToLower();
			default:
				return text;
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000512B8 File Offset: 0x0004F4B8
		internal string a(object A_1)
		{
			if (!JNSDI.a(A_1))
			{
				if (this.a == FormatMode.UseIFormattable)
				{
					if (A_1 != null && typeof(IFormattable).IsAssignableFrom(A_1.GetType()))
					{
						return ((IFormattable)A_1).ToString(this.c, JNSDI.a());
					}
				}
				else if (this.a == FormatMode.UseInputMask)
				{
					string text = MaskEdit.a(A_1, this.InputMask);
					switch (this.a)
					{
					case CharacterCasing.Upper:
						return text.ToUpper();
					case CharacterCasing.Lower:
						return text.ToLower();
					default:
						return text;
					}
				}
				else if (this.c.Length > 0)
				{
					return string.Format(JNSDI.a(), this.c, new object[]
					{
						A_1
					});
				}
				return JNSDI.a(A_1);
			}
			return global::a.a("");
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0005138B File Offset: 0x0004F58B
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x00051398 File Offset: 0x0004F598
		[DefaultValue(GroupInterval.Value)]
		[Description("Determines how groups should be calculated.")]
		[Category("Groups")]
		public GroupInterval DefaultGroupInterval
		{
			get
			{
				return JNSDA.a(base.BaseGroupInterval);
			}
			set
			{
				base.BaseGroupInterval = JNSDA.a(value);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x000513A6 File Offset: 0x0004F5A6
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x000513AE File Offset: 0x0004F5AE
		[DefaultValue(EditTarget.Value)]
		[Description("Determines if the formatted text or the plain value should be used when editing a cell.")]
		[Category("Edit")]
		public EditTarget EditTarget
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

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x000513B7 File Offset: 0x0004F5B7
		[Browsable(false)]
		public GridEXColumnSet ColumnSet
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x000513BF File Offset: 0x0004F5BF
		internal void f()
		{
			this.a = null;
			this.j = -1;
			this.k = -1;
			this.l = -1;
			this.m = -1;
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000513E4 File Offset: 0x0004F5E4
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000513EC File Offset: 0x0004F5EC
		[Category("ColumnSet")]
		[Description("Specifies which row of a column set the column is placed.")]
		[DefaultValue(-1)]
		public int ColumnSetRow
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.a == null)
				{
					throw new InvalidOperationException(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒻᓘᓠᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝ"));
				}
				if (value < 0 || value > this.Table.ColumnSetRowCount - 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.j)
				{
					int col = this.k;
					int rowSpan = this.m;
					int colSpan = this.l;
					if (value + this.m > this.Table.ColumnSetRowCount)
					{
						rowSpan = this.Table.ColumnSetRowCount - value;
					}
					GridEXColumnSet gridEXColumnSet = this.a;
					gridEXColumnSet.Remove(this);
					gridEXColumnSet.Add(this, value, col, rowSpan, colSpan);
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00051485 File Offset: 0x0004F685
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x00051490 File Offset: 0x0004F690
		[Category("ColumnSet")]
		[DefaultValue(-1)]
		[Description("Specifies which column of a column set the object is placed.")]
		public int ColumnSetColumn
		{
			get
			{
				return this.k;
			}
			set
			{
				if (this.a == null)
				{
					throw new InvalidOperationException(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝᒬᓘᓕᓞᓖᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝ"));
				}
				if (value < 0 || value > this.a.ColumnCount - 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.k)
				{
					int row = this.j;
					int rowSpan = this.m;
					int colSpan = this.l;
					if (value + this.l > this.a.ColumnCount)
					{
						colSpan = this.a.ColumnCount - value;
					}
					GridEXColumnSet gridEXColumnSet = this.a;
					gridEXColumnSet.Remove(this);
					gridEXColumnSet.Add(this, row, value, rowSpan, colSpan);
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00051529 File Offset: 0x0004F729
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x00051534 File Offset: 0x0004F734
		[Description("Specifies the number of columns in a column set, the object will span.")]
		[DefaultValue(-1)]
		[Category("ColumnSet")]
		public int ColSpan
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.a == null)
				{
					throw new InvalidOperationException(global::a.a("ᒬᓘᓕᒼᓙᓊᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝ"));
				}
				if (value < 1 || value + this.k > this.a.ColumnCount)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.l)
				{
					int row = this.j;
					int rowSpan = this.m;
					int col = this.k;
					GridEXColumnSet gridEXColumnSet = this.a;
					gridEXColumnSet.Remove(this);
					gridEXColumnSet.Add(this, row, col, rowSpan, value);
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x000515AF File Offset: 0x0004F7AF
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x000515B8 File Offset: 0x0004F7B8
		[Description("Specifies the number of rows in a column set, the object will span.")]
		[Category("ColumnSet")]
		[DefaultValue(-1)]
		public int RowSpan
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.a == null)
				{
					throw new InvalidOperationException(global::a.a("ᒻᓘᓠᒼᓙᓊᓗᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᓌᓘᓕᓞᓖᓗᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒬᓘᓕᓞᓖᓗᒼᓎᓝ"));
				}
				if (value < 1 || value + this.j > this.Table.ColumnSetRowCount)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.m)
				{
					int row = this.j;
					int colSpan = this.l;
					int col = this.k;
					GridEXColumnSet gridEXColumnSet = this.a;
					gridEXColumnSet.Remove(this);
					gridEXColumnSet.Add(this, row, col, value, colSpan);
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00051633 File Offset: 0x0004F833
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0005163B File Offset: 0x0004F83B
		[Description("Specifies the left margin of the cells that belong to the column.")]
		[DefaultValue(1)]
		[Category("Layout")]
		public int LeftMargin
		{
			get
			{
				return this.n;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException(global::a.a(""));
				}
				if (value != this.n)
				{
					this.n = value;
					this.c();
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00051667 File Offset: 0x0004F867
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0005166F File Offset: 0x0004F86F
		[Description("Specifies the top margin of the cells that belong to the column.")]
		[DefaultValue(1)]
		[Category("Layout")]
		public int TopMargin
		{
			get
			{
				return this.o;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.o)
				{
					this.o = value;
					this.c();
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00051691 File Offset: 0x0004F891
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x00051699 File Offset: 0x0004F899
		[Description("Specifies the right margin of the cells that belong to the column.")]
		[DefaultValue(1)]
		[Category("Layout")]
		public int RightMargin
		{
			get
			{
				return this.p;
			}
			set
			{
				if (value != this.p)
				{
					this.p = value;
					this.c();
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x000516B1 File Offset: 0x0004F8B1
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x000516B9 File Offset: 0x0004F8B9
		[DefaultValue(1)]
		[Description("Specifies the bottom margin of the cells that belong to the column.")]
		[Category("Layout")]
		public int BottomMargin
		{
			get
			{
				return this.q;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.q)
				{
					this.q = value;
					this.c();
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x000516DB File Offset: 0x0004F8DB
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x000516E3 File Offset: 0x0004F8E3
		[Description("Determines how the text is aligned in the cells that belong to the column.")]
		[Category("Display")]
		[DefaultValue(TextAlignment.Empty)]
		public TextAlignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x00051718 File Offset: 0x0004F918
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x00051720 File Offset: 0x0004F920
		[Category("Display")]
		[DefaultValue(TextAlignment.Empty)]
		[Description("Determines how the line(s) of text are aligned in the cells that belong to the column.")]
		public TextAlignment LineAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.c();
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00051755 File Offset: 0x0004F955
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x0005175D File Offset: 0x0004F95D
		[Category("Display")]
		[Description("Determines how text is aligned in the column header.\n\rIf Empty, TextAlignment in HeaderFormatStyle is used.")]
		[DefaultValue(TextAlignment.Empty)]
		public TextAlignment HeaderAlignment
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.c)
				{
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00051792 File Offset: 0x0004F992
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x0005179A File Offset: 0x0004F99A
		[DefaultValue(TextAlignment.Empty)]
		[Category("Display")]
		[Description("Determines how the line(s) of text are aligned in the header.\n\rIf Empty, LineAlignment in HeaderFormatStyle is used.")]
		public TextAlignment HeaderLineAlignment
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.d)
				{
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000517D0 File Offset: 0x0004F9D0
		internal JNSCC a(GridEXFormatStyle A_1, TextAlignment A_2, bool A_3)
		{
			TextAlignment textAlignment = this.a;
			this.a = A_2;
			JNSCC result = this.a(A_1, A_3);
			this.a = textAlignment;
			return result;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000517FC File Offset: 0x0004F9FC
		internal JNSCC a(GridEXFormatStyle A_1, bool A_2)
		{
			JNSCC jnscc;
			if (this.a == Trimming.Ellipsis)
			{
				jnscc = new JNSCC(A_2, StringTrimming.EllipsisCharacter);
			}
			else
			{
				jnscc = new JNSCC(A_2);
			}
			if (this.a == TextAlignment.Empty)
			{
				jnscc.a(JNSDI.a(A_1.TextAlignment));
			}
			else
			{
				jnscc.a(JNSDI.a(this.a));
			}
			if (this.b == TextAlignment.Empty)
			{
				jnscc.b(JNSDI.b(A_1.LineAlignment));
			}
			else
			{
				jnscc.b(JNSDI.b(this.b));
			}
			jnscc.b(this.g);
			if (this.d())
			{
				jnscc.a(RightToLeft.Yes);
			}
			return jnscc;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0005189C File Offset: 0x0004FA9C
		internal JNSCC b(GridEXFormatStyle A_1, bool A_2)
		{
			JNSCC jnscc = new JNSCC(A_2);
			if (this.c == TextAlignment.Empty)
			{
				jnscc.a(JNSDI.a(A_1.TextAlignment));
			}
			else
			{
				jnscc.a(JNSDI.a(this.c));
			}
			if (this.a == Trimming.Ellipsis)
			{
				jnscc.a(StringTrimming.EllipsisCharacter);
			}
			if (this.d == TextAlignment.Empty)
			{
				jnscc.b(JNSDI.b(A_1.LineAlignment));
			}
			else
			{
				jnscc.b(JNSDI.b(this.d));
			}
			if (this.Table != null && this.Table.HeaderLines > 1)
			{
				jnscc.b(true);
			}
			return jnscc;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00051936 File Offset: 0x0004FB36
		internal TextAlignment a(GridEXFormatStyle A_1)
		{
			if (this.c == TextAlignment.Empty)
			{
				return A_1.TextAlignment;
			}
			return this.c;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00051950 File Offset: 0x0004FB50
		internal TextAlignment b(GridEXFormatStyle A_1)
		{
			TextAlignment textAlignment;
			if (this.d == TextAlignment.Empty)
			{
				textAlignment = A_1.LineAlignment;
			}
			else
			{
				textAlignment = this.d;
			}
			if (textAlignment == TextAlignment.Empty && this.Table != null && this.Table.HeaderLines > 1)
			{
				textAlignment = TextAlignment.Center;
			}
			return textAlignment;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00051991 File Offset: 0x0004FB91
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0005199C File Offset: 0x0004FB9C
		[Category("Column Totals")]
		[Description("The aggregate function whose result will be shown in total rows for a column.")]
		[DefaultValue(AggregateFunction.None)]
		public AggregateFunction AggregateFunction
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AggregateFunction), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					GridEX gridEX = this.GridEX;
					if (gridEX != null)
					{
						gridEX.ai();
					}
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x000519E6 File Offset: 0x0004FBE6
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x000519FB File Offset: 0x0004FBFB
		[Category("Data")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Description("Indicates whether the column sholud get its values from the data source.")]
		[Browsable(false)]
		[Obsolete("Bound property is obsolete. Use BoundMode property instead.")]
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Bound
		{
			get
			{
				return !this.o && this.BoundMode == ColumnBoundMode.Bound;
			}
			set
			{
				if (value)
				{
					this.BoundMode = ColumnBoundMode.Bound;
					return;
				}
				this.BoundMode = ColumnBoundMode.UnboundFetch;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00051A0F File Offset: 0x0004FC0F
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00051A1C File Offset: 0x0004FC1C
		[Description("Determines how cell values are retrieved")]
		[DefaultValue(ColumnBoundMode.Bound)]
		[Category("Data")]
		public ColumnBoundMode BoundMode
		{
			get
			{
				return JNSDA.a(base.BaseBoundMode);
			}
			set
			{
				base.BaseBoundMode = JNSDA.a(value);
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00051A2A File Offset: 0x0004FC2A
		internal int a()
		{
			return this.r;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00051A32 File Offset: 0x0004FC32
		internal void a(int A_1)
		{
			this.r = A_1;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00051A3B File Offset: 0x0004FC3B
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x00051A44 File Offset: 0x0004FC44
		[DefaultValue(false)]
		[Description("Indicates whether the column’s value will be displayed in the card caption bar.")]
		[Category("Card View")]
		public bool CardCaption
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					GridEXColumnCollection gridEXColumnCollection = this.a();
					if (gridEXColumnCollection == null)
					{
						this.i = value;
						return;
					}
					if (value)
					{
						foreach (object obj in gridEXColumnCollection)
						{
							GridEXColumn gridEXColumn = (GridEXColumn)obj;
							gridEXColumn.g();
						}
						this.i = true;
						gridEXColumnCollection.a = this;
					}
					else
					{
						gridEXColumnCollection.a = null;
						this.i = false;
					}
					this.c();
				}
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00051ADC File Offset: 0x0004FCDC
		internal void g()
		{
			this.i = false;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00051AE5 File Offset: 0x0004FCE5
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x00051AF0 File Offset: 0x0004FCF0
		[DefaultValue(false)]
		[Description("Indicates whether a column’s icon will be displayed in the card caption bar.")]
		[Category("Card View")]
		public bool CardIcon
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					GridEXColumnCollection gridEXColumnCollection = this.a();
					if (gridEXColumnCollection == null)
					{
						this.j = value;
						return;
					}
					if (value)
					{
						foreach (object obj in gridEXColumnCollection)
						{
							GridEXColumn gridEXColumn = (GridEXColumn)obj;
							gridEXColumn.h();
						}
						this.j = true;
						gridEXColumnCollection.b = this;
						return;
					}
					gridEXColumnCollection.b = null;
					this.j = false;
				}
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00051B80 File Offset: 0x0004FD80
		internal void h()
		{
			this.j = false;
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00051B89 File Offset: 0x0004FD89
		// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00051B91 File Offset: 0x0004FD91
		[Category("BoundImage Settings")]
		[Description("Specifies the color to treat as transparent.")]
		public Color BoundImageMaskColor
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

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x00051BAE File Offset: 0x0004FDAE
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x00051BB6 File Offset: 0x0004FDB6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The size in which bound images should be drawn.")]
		[Category("BoundImage Settings")]
		public Size BoundImageSize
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
					if (this.ColumnType == ColumnType.BoundImage)
					{
						this.c();
					}
				}
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00051BDC File Offset: 0x0004FDDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.BoundImageSize = Size.Empty;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00051BE9 File Offset: 0x0004FDE9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00051BF9 File Offset: 0x0004FDF9
		internal int b()
		{
			return this.j + this.m - 1;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00051C0A File Offset: 0x0004FE0A
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x00051C28 File Offset: 0x0004FE28
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("Format settings used to draw group rows that belong to the column.")]
		[Category("Groups")]
		public GridEXFormatStyle GroupRowStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.c)
				{
					if (value.a())
					{
						if (this.GridEX == null || this.GridEX != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.c != null && this.c.a == this)
					{
						this.c.a = null;
					}
					this.c = value;
					this.c();
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00051CB0 File Offset: 0x0004FEB0
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00051CB8 File Offset: 0x0004FEB8
		[Category("Edit")]
		[Description("Represents the input mask used when editing a control.")]
		[Editor(typeof(InputMaskEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string InputMask
		{
			get
			{
				return base.BaseMask;
			}
			set
			{
				base.BaseMask = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00051CC1 File Offset: 0x0004FEC1
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00051CC9 File Offset: 0x0004FEC9
		[Category("Edit")]
		[Description("Represents the character used to prompt a user for input when a mask is used.")]
		[DefaultValue('_')]
		public char MaskPrompt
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

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00051CDB File Offset: 0x0004FEDB
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00051CE3 File Offset: 0x0004FEE3
		[Description("Indicates whether literals should be included when updating a masked value.")]
		[DefaultValue(true)]
		[Category("Edit")]
		public bool IncludeLiterals
		{
			get
			{
				return this.k;
			}
			set
			{
				if (value != this.k)
				{
					this.k = value;
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00051CF5 File Offset: 0x0004FEF5
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00051CFD File Offset: 0x0004FEFD
		[DefaultValue(true)]
		[Description("Indicates whether the column should be shown in the field chooser window.")]
		[Category("Behavior")]
		public bool ShowInFieldChooser
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					if (this.GridEX != null)
					{
						this.GridEX.V();
					}
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00051D22 File Offset: 0x0004FF22
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x00051D2A File Offset: 0x0004FF2A
		[Category("Behavior")]
		[DefaultValue(ColumnPrintMode.PrintWhenVisible)]
		[Description("Determines when the column shulod be printed.")]
		public ColumnPrintMode PrintMode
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

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00051D33 File Offset: 0x0004FF33
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x00051D3C File Offset: 0x0004FF3C
		[TypeConverter(typeof(DropDownConverter))]
		[Description("The GridEXDropdown object that acts as the drop down list for the column.")]
		[Editor(typeof(DropDownEditor), typeof(UITypeEditor))]
		[Category("Combo Settings")]
		[DefaultValue(null)]
		public GridEXDropDown DropDown
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.DropDownCollection != null && value.DropDownCollection.GridEX != this.GridEX)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᓖᓞᓜᓝᒉᓋᓎᒉᓍᓎᓏᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᒭᓛᓘᓙᒭᓘᓠᓗᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᒰᓛᓒᓍᒮᓁᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.l(true);
					}
				}
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00051D9B File Offset: 0x0004FF9B
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x00051DA3 File Offset: 0x0004FFA3
		[Description("Indicates whether null values shuld be allowed in a check box column.")]
		[Category("CheckBox Settings")]
		[DefaultValue(false)]
		public bool CheckBoxTriState
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.m != value)
				{
					this.m = value;
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00051DB5 File Offset: 0x0004FFB5
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00051DBD File Offset: 0x0004FFBD
		[TypeConverter(typeof(ObjectTypeConverter))]
		[Description("Represents the actual value used when setting the value of a check box column to null.")]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Category("CheckBox Settings")]
		public object CheckBoxNullValue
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
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00051DCF File Offset: 0x0004FFCF
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x00051DD7 File Offset: 0x0004FFD7
		[TypeConverter(typeof(ObjectTypeConverter))]
		[Category("CheckBox Settings")]
		[DefaultValue(true)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[Description("Represents the actual value used when setting the value of the column to true.")]
		public object CheckBoxTrueValue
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
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00051DE9 File Offset: 0x0004FFE9
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00051DF1 File Offset: 0x0004FFF1
		[DefaultValue(false)]
		[TypeConverter(typeof(ObjectTypeConverter))]
		[Description("Represents the actual value used when setting the value of a chek box column to false.")]
		[Category("CheckBox Settings")]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		public object CheckBoxFalseValue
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

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00051E03 File Offset: 0x00050003
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00051E10 File Offset: 0x00050010
		[DefaultValue(ColumnCompareTarget.Value)]
		[Description("Indicates whether sort, find and filter operations sholud be done against the value or the display text of a cell.")]
		public ColumnCompareTarget CompareTarget
		{
			get
			{
				return JNSDA.a(base.BaseCompareTarget);
			}
			set
			{
				base.BaseCompareTarget = JNSDA.a(value);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00051E1E File Offset: 0x0005001E
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00051E26 File Offset: 0x00050026
		[Description("The text that will be displayed when a cell value is null or System.DBNull.")]
		[Category("Display")]
		[DefaultValue("")]
		public string NullText
		{
			get
			{
				return base.BaseNullText;
			}
			set
			{
				base.BaseNullText = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00051E2F File Offset: 0x0005002F
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00051E38 File Offset: 0x00050038
		[Category("Edit")]
		[Description("Determines how cells in the filter row will be edited.")]
		[DefaultValue(FilterEditType.SameAsEditType)]
		public FilterEditType FilterEditType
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
					switch (this.a)
					{
					case FilterEditType.NoEdit:
						this.BaseFilterEditType = Janus.Data.FilterEditType.NoEdit;
						break;
					case FilterEditType.TextBox:
						this.BaseFilterEditType = Janus.Data.FilterEditType.EditBox;
						break;
					case FilterEditType.SameAsEditType:
						this.BaseFilterEditType = Janus.Data.FilterEditType.Default;
						break;
					case FilterEditType.Combo:
						this.BaseFilterEditType = Janus.Data.FilterEditType.ComboBox;
						break;
					case FilterEditType.DropDownList:
					case FilterEditType.CheckBox:
						this.BaseFilterEditType = Janus.Data.FilterEditType.DropDownList;
						break;
					case FilterEditType.CalendarCombo:
						this.BaseFilterEditType = Janus.Data.FilterEditType.CalendarCombo;
						break;
					case FilterEditType.CalendarDropDown:
						this.BaseFilterEditType = Janus.Data.FilterEditType.CalendarDropDown;
						break;
					case FilterEditType.Custom:
						this.BaseFilterEditType = Janus.Data.FilterEditType.EditBox;
						break;
					}
					this.c();
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00051ED7 File Offset: 0x000500D7
		protected override FilterEditType BaseDefaultFilterEditType
		{
			get
			{
				if (this.ColumnType == ColumnType.CheckBox)
				{
					return Janus.Data.FilterEditType.DropDownList;
				}
				if (this.ColumnType == ColumnType.BoundImage)
				{
					return Janus.Data.FilterEditType.NoEdit;
				}
				if (this.DropDown != null)
				{
					return Janus.Data.FilterEditType.ComboBox;
				}
				if (this.ColumnType == ColumnType.Image)
				{
					return Janus.Data.FilterEditType.NoEdit;
				}
				return base.BaseDefaultFilterEditType;
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00051F0A File Offset: 0x0005010A
		internal GridEXValueListItemCollection a()
		{
			if (this.GridEX != null)
			{
				return this.GridEX.b(this);
			}
			return null;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00051F22 File Offset: 0x00050122
		[Browsable(false)]
		public bool IsGrouped
		{
			get
			{
				return this.Group != null;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00051F30 File Offset: 0x00050130
		[Browsable(false)]
		public GridEXGroup Group
		{
			get
			{
				if (this.Table == null)
				{
					return null;
				}
				foreach (object obj in this.Table.Groups)
				{
					GridEXGroup gridEXGroup = (GridEXGroup)obj;
					if (gridEXGroup.Column == this)
					{
						return gridEXGroup;
					}
				}
				return null;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00051FA4 File Offset: 0x000501A4
		[Browsable(false)]
		public GridEXSortKey SortKey
		{
			get
			{
				if (this.Table == null)
				{
					return null;
				}
				foreach (object obj in this.Table.SortKeys)
				{
					GridEXSortKey gridEXSortKey = (GridEXSortKey)obj;
					if (gridEXSortKey.Column == this)
					{
						return gridEXSortKey;
					}
				}
				return null;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00052018 File Offset: 0x00050218
		[Browsable(false)]
		public bool IsSorted
		{
			get
			{
				return this.SortKey != null;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00052025 File Offset: 0x00050225
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x0005202D File Offset: 0x0005022D
		[DefaultValue(InheritableBoolean.Default)]
		[Category("Behavior")]
		[Description("Indicates whether the column should be hidden when groupping by it.")]
		public InheritableBoolean HideWhenGrouped
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.c();
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0005203C File Offset: 0x0005023C
		internal bool b()
		{
			switch (this.a)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.Table != null && this.Table.m();
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0005207B File Offset: 0x0005027B
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00052083 File Offset: 0x00050283
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Indicates whether the column should be hidden when the user drops it outside the control.")]
		[Category("Behavior")]
		public InheritableBoolean AllowRemove
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.b = value;
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000520AC File Offset: 0x000502AC
		internal bool c()
		{
			switch (this.b)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return this.Table != null && this.Table.n();
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x000520EB File Offset: 0x000502EB
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x000520F3 File Offset: 0x000502F3
		[DefaultValue(Trimming.Ellipsis)]
		[Description("Determines how to trim a string so that it fits into the cell bounds.")]
		[Category("Display")]
		public Trimming Trimming
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Trimming), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00052128 File Offset: 0x00050328
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00052130 File Offset: 0x00050330
		[DefaultValue(ColumnOwnerDrawnMode.None)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Category("Behavior")]
		[Description("Specifies which areas of the column should be drawn by the developer.")]
		public ColumnOwnerDrawnMode OwnerDrawnMode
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

		// Token: 0x06000A49 RID: 2633 RVA: 0x00052148 File Offset: 0x00050348
		public void AutoSize()
		{
			if (this.GridEX != null)
			{
				this.GridEX.a(this, false);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00052165 File Offset: 0x00050365
		internal ButtonStyle a()
		{
			return this.a;
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0005216D File Offset: 0x0005036D
		internal void i()
		{
			if (!JNSDI.a(this.a))
			{
				this.a = null;
			}
			if (!JNSDI.a(this.b))
			{
				this.b = null;
			}
			if (!JNSDI.a(this.c))
			{
				this.c = null;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x000521AC File Offset: 0x000503AC
		internal object b(object A_1)
		{
			if (this.e != null && this.e != DBNull.Value)
			{
				return this.e;
			}
			if (this.Type != typeof(object))
			{
				if (A_1 == null && this.GridEX != null && this.GridEX.aQ().RootList is DataView)
				{
					try
					{
						DataColumn dataColumn = ((DataView)this.GridEX.aQ().RootList).Table.Columns[this.DataMember];
						if (dataColumn.DataType != typeof(string) || dataColumn.AllowDBNull)
						{
							return DBNull.Value;
						}
						return string.Empty;
					}
					catch
					{
						return DBNull.Value;
					}
				}
				if (A_1 is DataRowView)
				{
					try
					{
						DataColumn dataColumn2 = ((DataRowView)A_1).Row.Table.Columns[this.DataMember];
						if (dataColumn2.DataType != typeof(string) || dataColumn2.AllowDBNull)
						{
							return DBNull.Value;
						}
						return string.Empty;
					}
					catch
					{
						return DBNull.Value;
					}
				}
				if (this.Type == typeof(string))
				{
					return global::a.a("");
				}
				return null;
			}
			return null;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00052310 File Offset: 0x00050510
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00052318 File Offset: 0x00050518
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ObjectTypeConverter))]
		[Description("Represents the value stored in the data source when the value entered by the user is an empty string.")]
		[Browsable(false)]
		[Category("Edit")]
		public object EmptyStringValue
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00052321 File Offset: 0x00050521
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00052329 File Offset: 0x00050529
		[DefaultValue(null)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[Category("Edit")]
		[Description("Represents the default value for the column when adding a new row.")]
		[TypeConverter(typeof(ObjectTypeConverter))]
		public object DefaultValue
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00052332 File Offset: 0x00050532
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0005233A File Offset: 0x0005053A
		[Description("The minimum value an integer up down control can have.")]
		[Category("Integer UpDown Settings")]
		[DefaultValue(0)]
		public int UpDownMinimum
		{
			get
			{
				return this.u;
			}
			set
			{
				this.u = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00052343 File Offset: 0x00050543
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x0005234B File Offset: 0x0005054B
		[Description("The maximum value an integer up down control can have.")]
		[Category("Integer UpDown Settings")]
		[DefaultValue(100)]
		public int UpDownMaximum
		{
			get
			{
				return this.v;
			}
			set
			{
				this.v = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00052354 File Offset: 0x00050554
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0005235C File Offset: 0x0005055C
		[Category("Integer UpDown Settings")]
		[DefaultValue(1)]
		[Description("Indicates the increment or decrement in an integer up down control when the up or down buttons are clicked.")]
		public int UpDownIncrement
		{
			get
			{
				return this.w;
			}
			set
			{
				this.w = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00052365 File Offset: 0x00050565
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0005236D File Offset: 0x0005056D
		[DefaultValue(true)]
		[Category("Combo Settings")]
		[Description("Specifies whether values not in a value list or a dropdown should be allowed.")]
		public bool LimitToList
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00052376 File Offset: 0x00050576
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0005237E File Offset: 0x0005057E
		[Description("Indicates whether the column should act as checkbox column in a checked list.")]
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool ActAsSelector
		{
			get
			{
				return this.o;
			}
			set
			{
				if (value != this.o)
				{
					this.o = value;
					if (this.o)
					{
						this.BoundMode = ColumnBoundMode.UnboundFetch;
					}
					this.c();
				}
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x000523A5 File Offset: 0x000505A5
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x000523AD File Offset: 0x000505AD
		[Category("Behavior")]
		[DefaultValue(true)]
		[Description("Indicates whether an ActAsSelector column displays a check box in the header to allow the user to check all the rows at once.")]
		public bool UseHeaderSelector
		{
			get
			{
				return this.p;
			}
			set
			{
				if (value != this.p)
				{
					this.p = value;
					this.c();
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x000523C8 File Offset: 0x000505C8
		[Browsable(false)]
		public Type Type
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().PropertyType;
				}
				switch (this.DataTypeCode)
				{
				case TypeCode.DBNull:
					return typeof(DBNull);
				case TypeCode.Boolean:
					return typeof(bool);
				case TypeCode.Char:
					return typeof(char);
				case TypeCode.SByte:
					return typeof(sbyte);
				case TypeCode.Byte:
					return typeof(byte);
				case TypeCode.Int16:
					return typeof(short);
				case TypeCode.UInt16:
					return typeof(ushort);
				case TypeCode.Int32:
					return typeof(int);
				case TypeCode.UInt32:
					return typeof(uint);
				case TypeCode.Int64:
					return typeof(long);
				case TypeCode.UInt64:
					return typeof(ulong);
				case TypeCode.Single:
					return typeof(float);
				case TypeCode.Double:
					return typeof(double);
				case TypeCode.Decimal:
					return typeof(decimal);
				case TypeCode.DateTime:
					return typeof(DateTime);
				case TypeCode.String:
					return typeof(string);
				}
				return typeof(object);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000524FB File Offset: 0x000506FB
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00052503 File Offset: 0x00050703
		[DefaultValue(TypeCode.Object)]
		[Description("Determines the type of data in the column.")]
		public TypeCode DataTypeCode
		{
			get
			{
				return base.BaseDataTypeCode;
			}
			set
			{
				if (this.BoundMode == ColumnBoundMode.Bound)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓊᓝᓊᒽᓢᓙᓎᒬᓘᓍᓎᒉᓌᓊᓗᒉᓘᓗᓕᓢᒉᓋᓎᒉᓜᓎᓝᒉᓒᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓌᓘᓕᓞᓖᓗᓜᒗ"));
				}
				base.BaseDataTypeCode = value;
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00052524 File Offset: 0x00050724
		internal string a()
		{
			if (this.g != null)
			{
				return this.g;
			}
			if (this.Table != null)
			{
				return this.Table.b();
			}
			return global::a.a("");
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00052553 File Offset: 0x00050753
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0005255B File Offset: 0x0005075B
		[Description("The text to display in tool tips for cells that belong to the column.")]
		[DefaultValue(null)]
		public string CellToolTipText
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

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00052564 File Offset: 0x00050764
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0005256C File Offset: 0x0005076C
		[DefaultValue(null)]
		[Description("The text to display in tool tips for buttons in cells that belong to the column.")]
		public string ButtonToolTipText
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00052575 File Offset: 0x00050775
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0005257D File Offset: 0x0005077D
		[Description("Indicates which tool tip to use in cells that belong to this column.")]
		[DefaultValue(CellToolTip.Default)]
		public CellToolTip CellToolTip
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

		// Token: 0x06000A67 RID: 2663 RVA: 0x00052586 File Offset: 0x00050786
		internal CellToolTip a()
		{
			if (this.a != CellToolTip.Default)
			{
				return this.a;
			}
			if (this.Table != null)
			{
				return this.Table.a();
			}
			return CellToolTip.UseCellToolTipText;
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000525AC File Offset: 0x000507AC
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000525B4 File Offset: 0x000507B4
		[Description("Indicates whether the casing should be ignored when comparing text.")]
		[DefaultValue(true)]
		public bool CompareIgnoreCase
		{
			get
			{
				return base.BaseCompareIgnoreCase;
			}
			set
			{
				base.BaseCompareIgnoreCase = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000525BD File Offset: 0x000507BD
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x000525C5 File Offset: 0x000507C5
		[Category("Display")]
		[Description("Represents the character used to mask characters of a password in a non WordWrap column.")]
		[DefaultValue('\0')]
		public char PasswordChar
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					if (this.GridEX != null)
					{
						this.GridEX.l(true);
					}
				}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x000525EB File Offset: 0x000507EB
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x000525F4 File Offset: 0x000507F4
		[Category("Edit")]
		[Description("Indicates whether the control modifies the case of characters as they are typed.")]
		[DefaultValue(CharacterCasing.Normal)]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CharacterCasing), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.l(true);
					}
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00052642 File Offset: 0x00050842
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0005264A File Offset: 0x0005084A
		[Category("Edit")]
		[Description("Determines the behavior of the control when an invalid value has been entered by the user in a cell that belongs to the column.")]
		[DefaultValue(InvalidValueAction.Default)]
		public InvalidValueAction InvalidValueAction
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

		// Token: 0x06000A70 RID: 2672 RVA: 0x00052653 File Offset: 0x00050853
		internal InvalidValueAction a()
		{
			if (this.a == InvalidValueAction.Default && this.GridEX != null)
			{
				return this.GridEX.InvalidValueAction;
			}
			return this.a;
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00052677 File Offset: 0x00050877
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0005267F File Offset: 0x0005087F
		[Description("Determines which cells can be selected in the column when the Selectable property of the column is True.")]
		[DefaultValue(SelectableCells.RowCells | SelectableCells.NewRowCells | SelectableCells.FilterRowCells)]
		[Category("Behavior")]
		public SelectableCells SelectableCells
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

		// Token: 0x06000A73 RID: 2675 RVA: 0x00052688 File Offset: 0x00050888
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			this.c();
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00052690 File Offset: 0x00050890
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.GridEX;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00052698 File Offset: 0x00050898
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x000526A0 File Offset: 0x000508A0
		[DefaultValue(RightToLeft.Inherit)]
		[Description("Indicates whether cells are aligned to support locales using right-to-left fonts.")]
		public RightToLeft RightToLeft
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

		// Token: 0x06000A77 RID: 2679 RVA: 0x000526B8 File Offset: 0x000508B8
		internal bool d()
		{
			switch (this.a)
			{
			case RightToLeft.No:
				return false;
			case RightToLeft.Yes:
				return true;
			default:
			{
				GridEX gridEX = this.GridEX;
				return gridEX != null && gridEX.d();
			}
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x000526F2 File Offset: 0x000508F2
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x000526FA File Offset: 0x000508FA
		[DefaultValue(CheckBoxAlignment.Default)]
		[Description("Determines how the checkbox is aligned in the cells that belong to the column.")]
		public CheckBoxAlignment CheckBoxAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CheckBoxAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0005272F File Offset: 0x0005092F
		protected override JanusValueItemCollectionBase CreateValueList()
		{
			return new GridEXValueListItemCollection(this);
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00052737 File Offset: 0x00050937
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x0005273F File Offset: 0x0005093F
		[Description("Represents the property name from which to get the value of each element in the list bound to a cell.")]
		public string MultipleValueDataMember
		{
			get
			{
				return base.BaseMultipleValuesDataMember;
			}
			set
			{
				base.BaseMultipleValuesDataMember = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00052748 File Offset: 0x00050948
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00052750 File Offset: 0x00050950
		[DefaultValue(false)]
		[Description("Indicates whether the checkbox selector is shown inside the cells of the column.")]
		public bool ShowRowSelector
		{
			get
			{
				return this.q;
			}
			set
			{
				if (this.q != value)
				{
					this.q = value;
					if (this.GridEX != null)
					{
						this.c();
					}
				}
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00052770 File Offset: 0x00050970
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00052778 File Offset: 0x00050978
		[Description("Determines how the size of the column is calculated when AutoSize method is called or when the user double clicks the header border.")]
		[DefaultValue(ColumnAutoSizeMode.Default)]
		public ColumnAutoSizeMode AutoSizeMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ColumnAutoSizeMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000527A7 File Offset: 0x000509A7
		internal ColumnAutoSizeMode a(GridEX A_1)
		{
			if (this.a == ColumnAutoSizeMode.Default)
			{
				return A_1.ColumnAutoSizeMode;
			}
			return this.a;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x000527BF File Offset: 0x000509BF
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000527C7 File Offset: 0x000509C7
		[DefaultValue(true)]
		[Description("Determines whether AutoComplete functionality is used in a Combo or MultiColumnCombo column.")]
		public bool AutoComplete
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x000527D0 File Offset: 0x000509D0
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000527D8 File Offset: 0x000509D8
		[DefaultValue(FilterConditionOperator.Default)]
		public FilterConditionOperator DefaultFilterRowComparison
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterConditionOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.n();
					}
				}
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00052828 File Offset: 0x00050A28
		private ConditionOperator a()
		{
			FilterConditionOperator defaultFilterRowComparison = this.a;
			if (defaultFilterRowComparison == FilterConditionOperator.Default && this.GridEX != null)
			{
				defaultFilterRowComparison = this.GridEX.DefaultFilterRowComparison;
			}
			switch (defaultFilterRowComparison)
			{
			case FilterConditionOperator.Default:
				if (this.DataTypeCode == TypeCode.String || this.CompareTarget == ColumnCompareTarget.Text)
				{
					return ConditionOperator.BeginsWith;
				}
				return ConditionOperator.Equal;
			case FilterConditionOperator.Equal:
				return ConditionOperator.Equal;
			case FilterConditionOperator.NotEqual:
				return ConditionOperator.NotEqual;
			case FilterConditionOperator.GreaterThan:
				return ConditionOperator.GreaterThan;
			case FilterConditionOperator.GreaterThanOrEqual:
				return ConditionOperator.GreaterThanOrEqualTo;
			case FilterConditionOperator.LessThan:
				return ConditionOperator.LessThan;
			case FilterConditionOperator.LessThanOrEqual:
				return ConditionOperator.LessThanOrEqualTo;
			case FilterConditionOperator.Contains:
				return ConditionOperator.Contains;
			case FilterConditionOperator.NotContains:
				return ConditionOperator.NotContains;
			case FilterConditionOperator.EndsWith:
				return ConditionOperator.EndsWith;
			case FilterConditionOperator.BeginsWith:
				return ConditionOperator.BeginsWith;
			case FilterConditionOperator.IsEmpty:
				return ConditionOperator.IsEmpty;
			case FilterConditionOperator.NotIsEmpty:
				return ConditionOperator.NotIsEmpty;
			default:
				return ConditionOperator.Equal;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000528C7 File Offset: 0x00050AC7
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x000528E8 File Offset: 0x00050AE8
		public ConditionOperator FilterRowComparison
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Value;
				}
				return this.a();
			}
			set
			{
				if (!Enum.IsDefined(typeof(ConditionOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				switch (value)
				{
				case ConditionOperator.Between:
				case ConditionOperator.NotBetween:
					break;
				default:
					switch (value)
					{
					case ConditionOperator.IsNull:
					case ConditionOperator.NotIsNull:
					case ConditionOperator.In:
					case ConditionOperator.NotIn:
						goto IL_52;
					}
					if (this.a != value)
					{
						this.a = new ConditionOperator?(value);
						if (this.GridEX != null)
						{
							this.GridEX.n();
						}
					}
					return;
				}
				IL_52:
				throw new ArgumentException(string.Format(global::a.a("ᒬᓊᓗᓗᓘᓝᒉᓞᓜᓎᒉᓤᒙᓦᒉᓊᓜᒉᒯᓒᓕᓝᓎᓛᒻᓘᓠᒬᓘᓖᓙᓊᓛᓒᓜᓘᓗᒉᓒᓗᒉᓊᒉᓌᓘᓕᓞᓖᓗᒗ"), value));
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000529A3 File Offset: 0x00050BA3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFilterRowComparison()
		{
			this.a = null;
			if (this.GridEX != null)
			{
				this.GridEX.n();
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000529C4 File Offset: 0x00050BC4
		public bool ShouldSerializeFilterRowComparison()
		{
			return this.a != null;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x000529D1 File Offset: 0x00050BD1
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x000529DC File Offset: 0x00050BDC
		[DefaultValue(FilterRowButtonStyle.Default)]
		public FilterRowButtonStyle FilterRowButtonStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FilterRowButtonStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.GridEX != null)
					{
						this.GridEX.n();
					}
				}
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00052A29 File Offset: 0x00050C29
		internal FilterRowButtonStyle a()
		{
			if (this.a != FilterRowButtonStyle.Default)
			{
				return this.a;
			}
			if (this.GridEX != null)
			{
				return this.GridEX.FilterRowButtonStyle;
			}
			return FilterRowButtonStyle.ClearButton;
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00052A4F File Offset: 0x00050C4F
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x00052A57 File Offset: 0x00050C57
		[Description("Determines whether the None button is visible in the calendar dropdown.")]
		[DefaultValue(TriState.Empty)]
		public TriState CalendarNoneButtonVisible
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

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00052A60 File Offset: 0x00050C60
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00052A68 File Offset: 0x00050C68
		[Description("Determines whether the Today button is visible in the calendar dropdown.")]
		[DefaultValue(TriState.Empty)]
		public TriState CalendarTodayButtonVisible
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

		// Token: 0x04000368 RID: 872
		private const string _Deleted;

		// Token: 0x04000369 RID: 873
		private const string $FD$51F;

		// Token: 0x0400036A RID: 874
		private const string $FD$520;

		// Token: 0x0400036B RID: 875
		private const string $FD$521;

		// Token: 0x0400036C RID: 876
		private const string $FD$522;

		// Token: 0x0400036D RID: 877
		private const string $FD$523;

		// Token: 0x0400036E RID: 878
		private const string $FD$524;

		// Token: 0x0400036F RID: 879
		private const string $FD$525;

		// Token: 0x04000370 RID: 880
		private const string $FD$526;

		// Token: 0x04000371 RID: 881
		private const string $FD$527;

		// Token: 0x04000372 RID: 882
		private const string $FD$528;

		// Token: 0x04000373 RID: 883
		private const string $FD$529;

		// Token: 0x04000374 RID: 884
		private const string $FD$52A;

		// Token: 0x04000375 RID: 885
		private const string $FD$52B;

		// Token: 0x04000376 RID: 886
		private const string $FD$52C;

		// Token: 0x04000377 RID: 887
		private const SelectableCells _Deleted;

		// Token: 0x04000378 RID: 888
		private int a = -1;

		// Token: 0x04000379 RID: 889
		private SortIndicator a;

		// Token: 0x0400037A RID: 890
		private GridEXCustomGroup a;

		// Token: 0x0400037B RID: 891
		private bool a = true;

		// Token: 0x0400037C RID: 892
		private bool b = true;

		// Token: 0x0400037D RID: 893
		private bool c = true;

		// Token: 0x0400037E RID: 894
		private ButtonStyle a;

		// Token: 0x0400037F RID: 895
		private CellButtonDisplayMode a = CellButtonDisplayMode.CurrentCell;

		// Token: 0x04000380 RID: 896
		private CellButtonDisplayMode b;

		// Token: 0x04000381 RID: 897
		private string a = global::a.a("");

		// Token: 0x04000382 RID: 898
		private Image a;

		// Token: 0x04000383 RID: 899
		private GridEXFormatStyle a;

		// Token: 0x04000384 RID: 900
		internal int b = -1;

		// Token: 0x04000385 RID: 901
		internal int c = -1;

		// Token: 0x04000386 RID: 902
		private ColumnType a;

		// Token: 0x04000387 RID: 903
		private int d = -1;

		// Token: 0x04000388 RID: 904
		private string b = global::a.a("");

		// Token: 0x04000389 RID: 905
		private Image b;

		// Token: 0x0400038A RID: 906
		private EditType a = EditType.TextBox;

		// Token: 0x0400038B RID: 907
		private string c = global::a.a("");

		// Token: 0x0400038C RID: 908
		private FormatMode a = FormatMode.UseIFormattable;

		// Token: 0x0400038D RID: 909
		private string d;

		// Token: 0x0400038E RID: 910
		private string e = global::a.a("");

		// Token: 0x0400038F RID: 911
		private int e = -1;

		// Token: 0x04000390 RID: 912
		private Image c;

		// Token: 0x04000391 RID: 913
		private GridEXFormatStyle b;

		// Token: 0x04000392 RID: 914
		private string f = global::a.a("");

		// Token: 0x04000393 RID: 915
		private int f;

		// Token: 0x04000394 RID: 916
		private int g = 1;

		// Token: 0x04000395 RID: 917
		private int h = 1;

		// Token: 0x04000396 RID: 918
		private bool d = true;

		// Token: 0x04000397 RID: 919
		private bool e = true;

		// Token: 0x04000398 RID: 920
		private Janus.Windows.GridEX.SortOrder a;

		// Token: 0x04000399 RID: 921
		private object a;

		// Token: 0x0400039A RID: 922
		private GridEXValueListItemCollection a;

		// Token: 0x0400039B RID: 923
		private bool f = true;

		// Token: 0x0400039C RID: 924
		private bool g;

		// Token: 0x0400039D RID: 925
		private bool h = true;

		// Token: 0x0400039E RID: 926
		internal int i;

		// Token: 0x0400039F RID: 927
		private EditTarget a;

		// Token: 0x040003A0 RID: 928
		internal GridEXColumnSet a;

		// Token: 0x040003A1 RID: 929
		internal int j;

		// Token: 0x040003A2 RID: 930
		internal int k;

		// Token: 0x040003A3 RID: 931
		internal int l;

		// Token: 0x040003A4 RID: 932
		internal int m;

		// Token: 0x040003A5 RID: 933
		private int n = 1;

		// Token: 0x040003A6 RID: 934
		private int o = 1;

		// Token: 0x040003A7 RID: 935
		private int p = 1;

		// Token: 0x040003A8 RID: 936
		private int q = 1;

		// Token: 0x040003A9 RID: 937
		private TextAlignment a;

		// Token: 0x040003AA RID: 938
		private TextAlignment b;

		// Token: 0x040003AB RID: 939
		private TextAlignment c;

		// Token: 0x040003AC RID: 940
		private TextAlignment d;

		// Token: 0x040003AD RID: 941
		private AggregateFunction a;

		// Token: 0x040003AE RID: 942
		private int r;

		// Token: 0x040003AF RID: 943
		private bool i;

		// Token: 0x040003B0 RID: 944
		private bool j;

		// Token: 0x040003B1 RID: 945
		private Color a = Color.Empty;

		// Token: 0x040003B2 RID: 946
		private Size a = Size.Empty;

		// Token: 0x040003B3 RID: 947
		internal int s;

		// Token: 0x040003B4 RID: 948
		internal int t;

		// Token: 0x040003B5 RID: 949
		private GridEXFormatStyle c;

		// Token: 0x040003B6 RID: 950
		private char a;

		// Token: 0x040003B7 RID: 951
		private bool k = true;

		// Token: 0x040003B8 RID: 952
		private bool l = true;

		// Token: 0x040003B9 RID: 953
		private ColumnPrintMode a;

		// Token: 0x040003BA RID: 954
		private GridEXDropDown a;

		// Token: 0x040003BB RID: 955
		private bool m;

		// Token: 0x040003BC RID: 956
		private object b;

		// Token: 0x040003BD RID: 957
		private object c = true;

		// Token: 0x040003BE RID: 958
		private object d = false;

		// Token: 0x040003BF RID: 959
		private FilterEditType a;

		// Token: 0x040003C0 RID: 960
		private InheritableBoolean a;

		// Token: 0x040003C1 RID: 961
		private InheritableBoolean b;

		// Token: 0x040003C2 RID: 962
		private Trimming a = Trimming.Ellipsis;

		// Token: 0x040003C3 RID: 963
		private ColumnOwnerDrawnMode a;

		// Token: 0x040003C4 RID: 964
		private object e = DBNull.Value;

		// Token: 0x040003C5 RID: 965
		private object f;

		// Token: 0x040003C6 RID: 966
		private int u;

		// Token: 0x040003C7 RID: 967
		private int v = 100;

		// Token: 0x040003C8 RID: 968
		private int w = 1;

		// Token: 0x040003C9 RID: 969
		private bool n = true;

		// Token: 0x040003CA RID: 970
		private bool o;

		// Token: 0x040003CB RID: 971
		private bool p = true;

		// Token: 0x040003CC RID: 972
		private string g;

		// Token: 0x040003CD RID: 973
		private string h;

		// Token: 0x040003CE RID: 974
		private CellToolTip a;

		// Token: 0x040003CF RID: 975
		private char b;

		// Token: 0x040003D0 RID: 976
		private CharacterCasing a;

		// Token: 0x040003D1 RID: 977
		private InvalidValueAction a;

		// Token: 0x040003D2 RID: 978
		private SelectableCells a = SelectableCells.RowCells | SelectableCells.NewRowCells | SelectableCells.FilterRowCells;

		// Token: 0x040003D3 RID: 979
		private RightToLeft a = RightToLeft.Inherit;

		// Token: 0x040003D4 RID: 980
		private CheckBoxAlignment a;

		// Token: 0x040003D5 RID: 981
		private bool q;

		// Token: 0x040003D6 RID: 982
		private ColumnAutoSizeMode a = ColumnAutoSizeMode.Default;

		// Token: 0x040003D7 RID: 983
		private bool r = true;

		// Token: 0x040003D8 RID: 984
		private FilterConditionOperator a;

		// Token: 0x040003D9 RID: 985
		private ConditionOperator? a;

		// Token: 0x040003DA RID: 986
		private FilterRowButtonStyle a;

		// Token: 0x040003DB RID: 987
		private TriState a;

		// Token: 0x040003DC RID: 988
		private TriState b;
	}
}
