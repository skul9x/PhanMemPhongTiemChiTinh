using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000239 RID: 569
	public class ParameterFieldsRenderer : ReportRenderBase
	{
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0003627C File Offset: 0x0003527C
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00036294 File Offset: 0x00035294
		public bool Enabled
		{
			get
			{
				return this.m_enabled;
			}
			set
			{
				this.m_enabled = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x000362A0 File Offset: 0x000352A0
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x000362B8 File Offset: 0x000352B8
		public string CssClass
		{
			get
			{
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x000362C4 File Offset: 0x000352C4
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x000362DC File Offset: 0x000352DC
		public string InputInlineStyle
		{
			get
			{
				return this.m_inputInlineStyle;
			}
			set
			{
				this.m_inputInlineStyle = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x000362E8 File Offset: 0x000352E8
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00036300 File Offset: 0x00035300
		public string InlineStyle
		{
			get
			{
				return this.m_inlineStyle;
			}
			set
			{
				this.m_inlineStyle = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0003630C File Offset: 0x0003530C
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00036324 File Offset: 0x00035324
		public string LabelInlineStyle
		{
			get
			{
				return this.m_labelInlineStyle;
			}
			set
			{
				this.m_labelInlineStyle = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00036330 File Offset: 0x00035330
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00036348 File Offset: 0x00035348
		public string ControlID
		{
			get
			{
				return this.m_ControlID;
			}
			set
			{
				this.m_ControlID = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00036354 File Offset: 0x00035354
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0003636C File Offset: 0x0003536C
		public string FormName
		{
			get
			{
				return this.m_FormName;
			}
			set
			{
				this.m_FormName = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00036378 File Offset: 0x00035378
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00036390 File Offset: 0x00035390
		public string EventArgument
		{
			get
			{
				return this.m_EventArgument;
			}
			set
			{
				this.m_EventArgument = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0003639C File Offset: 0x0003539C
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x000363B4 File Offset: 0x000353B4
		public string AddText
		{
			get
			{
				return this.m_addText;
			}
			set
			{
				this.m_addText = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x000363C0 File Offset: 0x000353C0
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x000363D8 File Offset: 0x000353D8
		public string AddButtonImageURL
		{
			get
			{
				return this.m_addButtonImageURL;
			}
			set
			{
				this.m_addButtonImageURL = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x000363E4 File Offset: 0x000353E4
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x000363FC File Offset: 0x000353FC
		public string RemoveText
		{
			get
			{
				return this.m_removeText;
			}
			set
			{
				this.m_removeText = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00036408 File Offset: 0x00035408
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00036420 File Offset: 0x00035420
		public ButtonType AddButtonType
		{
			get
			{
				return this.m_addButtonType;
			}
			set
			{
				this.m_addButtonType = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0003642C File Offset: 0x0003542C
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00036444 File Offset: 0x00035444
		public string RemoveButtonImageURL
		{
			get
			{
				return this.m_removeButtonImageURL;
			}
			set
			{
				this.m_removeButtonImageURL = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00036450 File Offset: 0x00035450
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00036468 File Offset: 0x00035468
		public ButtonType RemoveButtonType
		{
			get
			{
				return this.m_removeButtonType;
			}
			set
			{
				this.m_removeButtonType = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00036474 File Offset: 0x00035474
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x0003648C File Offset: 0x0003548C
		public string SubmitText
		{
			get
			{
				return this.m_SubmitText;
			}
			set
			{
				this.m_SubmitText = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00036498 File Offset: 0x00035498
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x000364B0 File Offset: 0x000354B0
		public ButtonType SubmitButtonType
		{
			get
			{
				return this.m_submitButtonType;
			}
			set
			{
				this.m_submitButtonType = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x000364BC File Offset: 0x000354BC
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x000364D4 File Offset: 0x000354D4
		public string SubmitButtonImageURL
		{
			get
			{
				return this.m_submitButtonImageURL;
			}
			set
			{
				this.m_submitButtonImageURL = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x000364E0 File Offset: 0x000354E0
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x000364F8 File Offset: 0x000354F8
		public bool SubmitVisible
		{
			get
			{
				return this.m_SubmitVisible;
			}
			set
			{
				this.m_SubmitVisible = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00036504 File Offset: 0x00035504
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0003651C File Offset: 0x0003551C
		public HorizontalAlign SubmitButtonAlignment
		{
			get
			{
				return this.m_SubmitButtonAlignment;
			}
			set
			{
				this.m_SubmitButtonAlignment = value;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00036528 File Offset: 0x00035528
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00036540 File Offset: 0x00035540
		public bool ShowHeader
		{
			get
			{
				return this.m_showHeader;
			}
			set
			{
				this.m_showHeader = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0003654C File Offset: 0x0003554C
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00036564 File Offset: 0x00035564
		public HorizontalAlign LabelAlignment
		{
			get
			{
				return this.m_labelAlignment;
			}
			set
			{
				this.m_labelAlignment = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00036570 File Offset: 0x00035570
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x00036588 File Offset: 0x00035588
		public string ValueLabelText
		{
			get
			{
				return this.m_valueLabelText;
			}
			set
			{
				this.m_valueLabelText = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x00036594 File Offset: 0x00035594
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x000365AC File Offset: 0x000355AC
		public string ParametersLabelText
		{
			get
			{
				return this.m_parametersLabelText;
			}
			set
			{
				this.m_parametersLabelText = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000365B8 File Offset: 0x000355B8
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x000365D0 File Offset: 0x000355D0
		public virtual string ResourceVirtualPath
		{
			get
			{
				return this.m_ResourceVirtualPath;
			}
			set
			{
				this.m_ResourceVirtualPath = value;
			}
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000365DC File Offset: 0x000355DC
		private string GetParameterHeading(ParameterField field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (field.ReportName != null && field.ReportName.Length != 0)
			{
				object[] args = new object[]
				{
					(field.ParameterFieldName != null) ? HttpUtility.HtmlEncode(field.ParameterFieldName) : string.Empty,
					(field.ReportName != null) ? HttpUtility.HtmlEncode(field.ReportName) : string.Empty
				};
				stringBuilder.Append(string.Format(SharedSys.GetString("ID_ParameterInSubreport"), args));
			}
			else if (field.ParameterFieldName != null)
			{
				stringBuilder.Append(HttpUtility.HtmlEncode(field.ParameterFieldName));
			}
			if (field.PromptText != null)
			{
				stringBuilder.Append(": ");
				stringBuilder.Append(HttpUtility.HtmlEncode(field.PromptText));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000366C8 File Offset: 0x000356C8
		public static string GetObjectName(ParameterField field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SharedUtils.RemoveSpecialCharacters(field.ReportName));
			stringBuilder.Append(SharedUtils.RemoveSpecialCharacters(field.ParameterFieldName));
			return stringBuilder.ToString();
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0003670C File Offset: 0x0003570C
		private string GetValueType(ParameterField field)
		{
			return this.GetValueType(field.ParameterValueKind);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0003672C File Offset: 0x0003572C
		private string GetValueType(ParameterValueKind fType)
		{
			string result;
			switch (fType)
			{
			case ParameterValueKind.NumberParameter:
				result = "n";
				break;
			case ParameterValueKind.CurrencyParameter:
				result = "c";
				break;
			case ParameterValueKind.BooleanParameter:
				result = "b";
				break;
			case ParameterValueKind.DateParameter:
				result = "d";
				break;
			case ParameterValueKind.StringParameter:
				result = "text";
				break;
			case ParameterValueKind.DateTimeParameter:
				result = "dt";
				break;
			case ParameterValueKind.TimeParameter:
				result = "t";
				break;
			default:
				result = "";
				break;
			}
			return result;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x000367A4 File Offset: 0x000357A4
		private string GetSetFunctionFormat(ParameterField field)
		{
			string result;
			if (field.EnableAllowMultipleValue)
			{
				result = ParameterFieldsRenderer.PARA_MULTIVALUESETTING;
			}
			else if (field.DiscreteOrRangeKind != DiscreteOrRangeKind.DiscreteValue)
			{
				result = ParameterFieldsRenderer.PARA_SINGLERANGESETTING;
			}
			else
			{
				result = ParameterFieldsRenderer.PARA_SINGLEVALUESETTING;
			}
			return result;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000367EC File Offset: 0x000357EC
		private string GetTextBoxType(ParameterField field)
		{
			string result = string.Empty;
			if (field.EnableAllowEditingDefaultValue)
			{
				if (string.Compare(field.EditMask, "password", true) == 0)
				{
					result = "password";
				}
				else
				{
					result = "text";
				}
			}
			else
			{
				result = "hidden";
			}
			return result;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0003684C File Offset: 0x0003584C
		private string GetEditMaskSentence(ParameterField field)
		{
			string editMask = field.EditMask;
			string result;
			if (editMask == null || editMask.Length == 0 || string.Compare(editMask, "password", true) == 0)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(SharedSys.GetString("ID_EditmaskSentence"));
				stringBuilder.Append(" ");
				stringBuilder.Append(HttpUtility.HtmlEncode(editMask));
				stringBuilder.Append(".");
				result = string.Format(ParameterFieldsRenderer.PARA_RANGESENTENCE, new object[]
				{
					stringBuilder.ToString(),
					this.CssClass,
					this.LabelInlineStyle
				});
			}
			return result;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00036900 File Offset: 0x00035900
		private string GetRangeSentence(ParameterField field)
		{
			ParameterValueKind parameterValueKind = field.ParameterValueKind;
			string result;
			if (field.MinimumValue == null || field.MaximumValue == null)
			{
				result = string.Empty;
			}
			else
			{
				string displayDiscreteText = this.GetDisplayDiscreteText(field.MinimumValue, parameterValueKind, false);
				string displayDiscreteText2 = this.GetDisplayDiscreteText(field.MaximumValue, parameterValueKind, false);
				string text = string.Empty;
				if (displayDiscreteText != null && displayDiscreteText.Length > 0 && displayDiscreteText2 != null && displayDiscreteText2.Length > 0)
				{
					string text2;
					if (parameterValueKind == ParameterValueKind.StringParameter)
					{
						text2 = SharedSys.GetString("ID_StrRangeSentence");
					}
					else
					{
						text2 = SharedSys.GetString("ID_RangeSentence");
					}
					text2 = string.Format(text2, new object[]
					{
						displayDiscreteText,
						displayDiscreteText2
					});
					text = string.Format(ParameterFieldsRenderer.PARA_RANGESENTENCE, new object[]
					{
						text2,
						this.CssClass,
						this.LabelInlineStyle
					});
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00036A0C File Offset: 0x00035A0C
		private string GetSentence(ParameterField field)
		{
			string result;
			if (field.EditMask != null && field.EditMask.Length > 0)
			{
				result = this.GetEditMaskSentence(field);
			}
			else
			{
				result = this.GetRangeSentence(field);
			}
			return result;
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00036A54 File Offset: 0x00035A54
		private string GetDisplayDiscreteText(ParameterField paramField, ParameterDiscreteValue paramValue, ParameterValueKind fType, bool bDateOnly)
		{
			string displayDiscreteText = this.GetDisplayDiscreteText(paramValue.Value, fType, bDateOnly);
			string text = paramValue.Description;
			if (text == null)
			{
				text = string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (paramField.DefaultValueDisplayType == DefaultValueDisplayType.DescriptionAndValue)
			{
				stringBuilder.Append(displayDiscreteText);
				if (text.Length > 0)
				{
					stringBuilder.Append(" - ");
				}
			}
			stringBuilder.Append(HttpUtility.HtmlEncode(text));
			return stringBuilder.ToString();
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00036AE4 File Offset: 0x00035AE4
		private string GetDisplayDiscreteText(object obj, ParameterValueKind fType, bool bDateOnly)
		{
			switch (fType)
			{
			case ParameterValueKind.DateParameter:
			case ParameterValueKind.DateTimeParameter:
			case ParameterValueKind.TimeParameter:
				return string.Format(ParameterFieldsRenderer.SET_DT_DISPLAY_TEXT, new object[]
				{
					this.GetDisplayDiscreteValue(obj, fType, bDateOnly)
				});
			}
			return this.GetDisplayDiscreteValue(obj, fType, bDateOnly);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00036B40 File Offset: 0x00035B40
		private string GetDisplayDiscreteValue(ParameterDiscreteValue paramValue, ParameterValueKind fType, bool bDateOnly)
		{
			return this.GetDisplayDiscreteValue(paramValue.Value, fType, bDateOnly);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x00036B60 File Offset: 0x00035B60
		private string GetDisplayDiscreteValue(object obj, ParameterValueKind fType, bool bDateOnly)
		{
			string result;
			if (obj == null)
			{
				result = string.Empty;
			}
			else
			{
				switch (fType)
				{
				case ParameterValueKind.NumberParameter:
				case ParameterValueKind.CurrencyParameter:
					if (obj is double)
					{
						return ((double)obj).ToString("N2", SharedUtils.GetClientCulture().NumberFormat);
					}
					return obj.ToString();
				case ParameterValueKind.DateParameter:
				case ParameterValueKind.DateTimeParameter:
				case ParameterValueKind.TimeParameter:
				{
					DateTime time = Convert.ToDateTime(obj);
					System.Globalization.Calendar calendar = SharedUtils.GetClientCulture().Calendar;
					int year = calendar.GetYear(time);
					int month = calendar.GetMonth(time);
					int dayOfMonth = calendar.GetDayOfMonth(time);
					int hour = calendar.GetHour(time);
					int minute = calendar.GetMinute(time);
					int second = calendar.GetSecond(time);
					if (fType == ParameterValueKind.DateParameter)
					{
						return string.Concat(new object[]
						{
							"Date(",
							year,
							",",
							month,
							",",
							dayOfMonth,
							")"
						});
					}
					if (fType != ParameterValueKind.DateTimeParameter)
					{
						return string.Concat(new object[]
						{
							"Time(",
							hour,
							",",
							minute,
							",",
							second,
							")"
						});
					}
					if (bDateOnly)
					{
						return string.Concat(new object[]
						{
							"Date(",
							year,
							",",
							month,
							",",
							dayOfMonth,
							")"
						});
					}
					return string.Concat(new object[]
					{
						"DateTime(",
						year,
						",",
						month,
						",",
						dayOfMonth,
						",",
						hour,
						",",
						minute,
						",",
						second,
						")"
					});
				}
				}
				result = HttpUtility.HtmlEncode(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00036E1C File Offset: 0x00035E1C
		private string GetDisplayRangeText(ParameterRangeValue paramValue, ParameterValueKind fType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string valueType = this.GetValueType(fType);
			if (paramValue.LowerBoundType == RangeBoundType.BoundInclusive && paramValue.UpperBoundType == RangeBoundType.NoBound)
			{
				text = "L_FROM";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.NoBound && paramValue.UpperBoundType == RangeBoundType.BoundInclusive)
			{
				text = "L_TO";
				text2 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.BoundExclusive && paramValue.UpperBoundType == RangeBoundType.NoBound)
			{
				text = "L_AFTER";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.NoBound && paramValue.UpperBoundType == RangeBoundType.BoundExclusive)
			{
				text = "L_BEFORE";
				text2 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.BoundInclusive && paramValue.UpperBoundType == RangeBoundType.BoundInclusive)
			{
				text = "L_FROM_TO";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
				text3 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.BoundExclusive && paramValue.UpperBoundType == RangeBoundType.BoundInclusive)
			{
				text = "L_AFTER_TO";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
				text3 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.BoundExclusive && paramValue.UpperBoundType == RangeBoundType.BoundExclusive)
			{
				text = "L_AFTER_BEFORE";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
				text3 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			else if (paramValue.LowerBoundType == RangeBoundType.BoundInclusive && paramValue.UpperBoundType == RangeBoundType.BoundExclusive)
			{
				text = "L_FROM_BEFORE";
				text2 = this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false);
				text3 = this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false);
			}
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.GET_RANGEVALUE_DISPLAY, new object[]
			{
				text,
				text2,
				text3,
				valueType
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003708C File Offset: 0x0003608C
		private string GetDisplayRangeValue(ParameterRangeValue paramValue, ParameterValueKind fType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			switch (paramValue.LowerBoundType)
			{
			case RangeBoundType.BoundExclusive:
				stringBuilder.Append("(");
				break;
			case RangeBoundType.BoundInclusive:
				stringBuilder.Append("[");
				break;
			default:
				stringBuilder.Append("{");
				break;
			}
			if (paramValue.LowerBoundType != RangeBoundType.NoBound)
			{
				stringBuilder.Append(this.GetDisplayDiscreteValue(paramValue.StartValue, fType, false));
			}
			stringBuilder.Append(ParameterFieldsRenderer.PARAM_RANGE_SEPARATOR);
			if (paramValue.UpperBoundType != RangeBoundType.NoBound)
			{
				stringBuilder.Append(this.GetDisplayDiscreteValue(paramValue.EndValue, fType, false));
			}
			switch (paramValue.UpperBoundType)
			{
			case RangeBoundType.BoundExclusive:
				stringBuilder.Append(")");
				break;
			case RangeBoundType.BoundInclusive:
				stringBuilder.Append("]");
				break;
			default:
				stringBuilder.Append("}");
				break;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00037184 File Offset: 0x00036184
		private bool CurrentValueIsNULL(ParameterField field)
		{
			bool result;
			if (field.CurrentValues.Count != 1)
			{
				result = false;
			}
			else
			{
				ParameterValue parameterValue = field.CurrentValues[0];
				if (parameterValue is ParameterDiscreteValue)
				{
					ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)parameterValue;
					if (parameterDiscreteValue.Value == null)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x000371EC File Offset: 0x000361EC
		private string GetBooleanDropdown(ParameterField field, string paramName)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (field.CurrentValues.Count == 1)
			{
				ParameterValue parameterValue = field.CurrentValues[0];
				if (parameterValue.Kind == DiscreteOrRangeKind.DiscreteValue && ((ParameterDiscreteValue)parameterValue).Value != null)
				{
					bool flag = (bool)((ParameterDiscreteValue)parameterValue).Value;
					if (flag)
					{
						text = "Selected";
					}
					else
					{
						text2 = "Selected";
					}
				}
			}
			return string.Format(ParameterFieldsRenderer.PARA_BOOLTYPEDROPDOWN, new object[]
			{
				SharedSys.GetString("ID_True"),
				SharedSys.GetString("ID_False"),
				paramName,
				this.Enabled ? string.Empty : "disabled=\"disabled\"",
				this.CssClass,
				this.InputInlineStyle,
				text,
				text2
			});
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x000372EC File Offset: 0x000362EC
		private string GetLowerOptionsDropdown(ParameterField field, string paramName)
		{
			bool flag = false;
			RangeBoundType rangeBoundType = RangeBoundType.BoundInclusive;
			if (!this.CurrentValueIsNULL(field) && !field.EnableAllowMultipleValue && field.CurrentValues.Count == 1)
			{
				if (field.CurrentValues[0] is ParameterDiscreteValue)
				{
					flag = true;
				}
				else
				{
					ParameterRangeValue parameterRangeValue = (ParameterRangeValue)field.CurrentValues[0];
					rangeBoundType = parameterRangeValue.LowerBoundType;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_FROM"),
				SharedSys.GetString("ID_RANGE_FROM"),
				(!flag && rangeBoundType == RangeBoundType.BoundInclusive) ? "selected" : string.Empty
			}));
			if (field.DiscreteOrRangeKind == DiscreteOrRangeKind.DiscreteAndRangeValue)
			{
				stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
				{
					SharedSys.GetString("ID_RANGE_EXACTLY"),
					SharedSys.GetString("ID_RANGE_EXACTLY"),
					flag ? "selected" : string.Empty
				}));
			}
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_AFTER"),
				SharedSys.GetString("ID_RANGE_AFTER"),
				(!flag && rangeBoundType == RangeBoundType.BoundExclusive) ? "selected" : string.Empty
			}));
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_NO_LOWER"),
				SharedSys.GetString("ID_RANGE_NO_LOWER"),
				(!flag && rangeBoundType == RangeBoundType.NoBound) ? "selected" : string.Empty
			}));
			return string.Format(ParameterFieldsRenderer.PARA_DROPDOWN_LOWER_OPTIONS, new object[]
			{
				stringBuilder,
				paramName,
				this.Enabled ? string.Empty : "disabled=\"disabled\"",
				this.CssClass,
				this.InputInlineStyle
			});
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00037508 File Offset: 0x00036508
		private string GetUpperOptionsDropdown(ParameterField field, string paramName)
		{
			RangeBoundType rangeBoundType = RangeBoundType.BoundInclusive;
			if (!this.CurrentValueIsNULL(field) && !field.EnableAllowMultipleValue && field.CurrentValues.Count == 1)
			{
				if (field.CurrentValues[0] is ParameterRangeValue)
				{
					ParameterRangeValue parameterRangeValue = (ParameterRangeValue)field.CurrentValues[0];
					rangeBoundType = parameterRangeValue.UpperBoundType;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_TO"),
				SharedSys.GetString("ID_RANGE_TO"),
				(rangeBoundType == RangeBoundType.BoundInclusive) ? "selected" : string.Empty
			}));
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_BEFORE"),
				SharedSys.GetString("ID_RANGE_BEFORE"),
				(rangeBoundType == RangeBoundType.BoundExclusive) ? "selected" : string.Empty
			}));
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
			{
				SharedSys.GetString("ID_RANGE_NO_UPPER"),
				SharedSys.GetString("ID_RANGE_NO_UPPER"),
				(rangeBoundType == RangeBoundType.NoBound) ? "selected" : string.Empty
			}));
			return string.Format(ParameterFieldsRenderer.PARA_DROPDOWN_UPPER_OPTIONS, new object[]
			{
				stringBuilder,
				paramName,
				this.Enabled ? string.Empty : "disabled=\"disabled\"",
				this.CssClass,
				this.InputInlineStyle
			});
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x000376B4 File Offset: 0x000366B4
		private string GetDropdown(ParameterField field, string dropdown, string paramName, string suffix, string type)
		{
			ParameterValueKind parameterValueKind = field.ParameterValueKind;
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			ParameterValues defaultValues = field.DefaultValues;
			int count = field.DefaultValues.Count;
			object obj = null;
			string b = string.Empty;
			bool flag2 = this.CurrentValueIsNULL(field);
			bool flag3 = false;
			if (!flag2 && !field.EnableAllowMultipleValue && field.CurrentValues.Count == 1)
			{
				if (suffix == "DiscreteValue")
				{
					obj = ((ParameterDiscreteValue)field.CurrentValues[0]).Value;
				}
				else if (suffix == "LowerBound")
				{
					if (((ParameterRangeValue)field.CurrentValues[0]).LowerBoundType != RangeBoundType.NoBound)
					{
						obj = ((ParameterRangeValue)field.CurrentValues[0]).StartValue;
					}
				}
				else if (((ParameterRangeValue)field.CurrentValues[0]).UpperBoundType != RangeBoundType.NoBound)
				{
					obj = ((ParameterRangeValue)field.CurrentValues[0]).EndValue;
				}
			}
			if (obj != null)
			{
				b = this.GetDisplayDiscreteValue(obj, parameterValueKind, false);
			}
			for (int i = 0; i < count; i++)
			{
				ParameterValue parameterValue = defaultValues[i];
				if (!(parameterValue is ParameterDiscreteValue))
				{
					break;
				}
				string displayDiscreteText = this.GetDisplayDiscreteText(field, (ParameterDiscreteValue)parameterValue, parameterValueKind, false);
				if (displayDiscreteText != null)
				{
					string displayDiscreteValue = this.GetDisplayDiscreteValue((ParameterDiscreteValue)parameterValue, parameterValueKind, false);
					if (displayDiscreteValue != null)
					{
						flag = false;
						if (field.EnableAllowEditingDefaultValue && i == 0)
						{
							stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
							{
								"_crUseValue_",
								SharedSys.GetString("ID_USE_VALUE"),
								"selected"
							}));
							flag3 = true;
						}
						if (field.EnableNullValue && i == 0)
						{
							stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
							{
								"_crNULL_",
								SharedSys.GetString("ID_NoValue"),
								flag2 ? "selected" : string.Empty
							}));
						}
						if (flag3)
						{
							stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
							{
								displayDiscreteValue,
								displayDiscreteText,
								string.Empty
							}));
						}
						else
						{
							stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
							{
								displayDiscreteValue,
								displayDiscreteText,
								(displayDiscreteValue == b) ? "selected" : string.Empty
							}));
						}
					}
				}
			}
			string result;
			if (!flag)
			{
				result = string.Format(dropdown, new object[]
				{
					stringBuilder,
					paramName,
					type,
					suffix,
					this.Enabled ? string.Empty : "disabled=\"disabled\"",
					this.CssClass,
					this.InputInlineStyle
				});
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00037A34 File Offset: 0x00036A34
		private string GetSelectButton(ParameterField field, string paramName)
		{
			string format = string.Empty;
			string text = string.Empty;
			switch (this.AddButtonType)
			{
			case ButtonType.LinkButton:
				format = ParameterFieldsRenderer.PARA_SELECTLINKBUTTON;
				text = HttpUtility.HtmlEncode(this.AddText);
				goto IL_5C;
			case ButtonType.ImageButton:
				format = ParameterFieldsRenderer.PARA_SELECTIMAGEBUTTON;
				text = this.AddButtonImageURL;
				goto IL_5C;
			}
			format = ParameterFieldsRenderer.PARA_SELECTBUTTON;
			text = this.AddText;
			IL_5C:
			string text2 = string.Format(ParameterFieldsRenderer.SELECTBUTTON_EVENTHANDLER, new object[]
			{
				this.FormName,
				this.GetValueType(field),
				paramName
			});
			return string.Format(format, new object[]
			{
				text,
				this.Enabled ? string.Empty : "disabled=\"disabled\"",
				this.CssClass,
				this.InputInlineStyle,
				this.Enabled ? text2 : string.Empty
			});
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00037B28 File Offset: 0x00036B28
		private string GetRangeSelectButton(ParameterField field, string paramName)
		{
			string text = string.Empty;
			if (field.DiscreteOrRangeKind == DiscreteOrRangeKind.DiscreteAndRangeValue)
			{
				text = ParameterFieldsRenderer.DISCRETERANGESELECTBUTTON_EVENTHANDLER;
			}
			else
			{
				text = ParameterFieldsRenderer.RANGESELECTBUTTON_EVENTHANDLER;
			}
			text = string.Format(text, new object[]
			{
				this.FormName,
				this.GetValueType(field),
				paramName
			});
			string format = string.Empty;
			string text2 = string.Empty;
			switch (this.AddButtonType)
			{
			case ButtonType.LinkButton:
				format = ParameterFieldsRenderer.PARA_SELECTLINKBUTTON;
				text2 = HttpUtility.HtmlEncode(this.AddText);
				goto IL_B1;
			case ButtonType.ImageButton:
				format = ParameterFieldsRenderer.PARA_SELECTIMAGEBUTTON;
				text2 = this.AddButtonImageURL;
				goto IL_B1;
			}
			format = ParameterFieldsRenderer.PARA_SELECTBUTTON;
			text2 = this.AddText;
			IL_B1:
			return string.Format(format, new object[]
			{
				text2,
				this.Enabled ? string.Empty : "disabled=\"disabled\"",
				this.CssClass,
				this.InputInlineStyle,
				this.Enabled ? text : string.Empty
			});
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00037C40 File Offset: 0x00036C40
		private string GetCalendarButton(string paramName, string suffix)
		{
			string result;
			if (this.Enabled)
			{
				object[] args = new object[]
				{
					this.m_FormName,
					paramName + suffix,
					this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/html/",
					this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/images/toolbar/",
					paramName + suffix + "Hidden",
					SharedSys.GetString("ID_CalendarButtonDescription")
				};
				result = string.Format(ParameterFieldsRenderer.PARA_DATEBUTTON, args);
			}
			else
			{
				result = string.Format(ParameterFieldsRenderer.DISABLED_PARA_DATEBUTTON, new object[]
				{
					"/CrystalReportWebFormViewer4/images/toolbar/"
				});
			}
			return result;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x00037CE8 File Offset: 0x00036CE8
		private string GetTimeDropdowns(object currentValue, string paramName, string suffix)
		{
			string text = "0";
			string text2 = "0";
			string text3 = "0";
			if (currentValue != null)
			{
				DateTime time = (DateTime)currentValue;
				System.Globalization.Calendar calendar = SharedUtils.GetClientCulture().Calendar;
				text = calendar.GetHour(time).ToString();
				text2 = calendar.GetMinute(time).ToString();
				text3 = calendar.GetSecond(time).ToString();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.TIME_EDITABLES, new object[]
			{
				paramName,
				suffix,
				this.Enabled ? "true" : "false",
				this.CssClass,
				this.InputInlineStyle,
				text,
				text2,
				text3
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x00037DD4 File Offset: 0x00036DD4
		private string GetEditables(ParameterField field, string paramName, string suffix)
		{
			string result;
			if (!field.EnableAllowEditingDefaultValue)
			{
				result = string.Empty;
			}
			else
			{
				object obj = null;
				if (!this.CurrentValueIsNULL(field) && !field.EnableAllowMultipleValue && field.CurrentValues.Count == 1)
				{
					if (suffix == "DiscreteValue")
					{
						obj = ((ParameterDiscreteValue)field.CurrentValues[0]).Value;
					}
					else if (suffix == "LowerBound")
					{
						if (((ParameterRangeValue)field.CurrentValues[0]).LowerBoundType != RangeBoundType.NoBound)
						{
							obj = ((ParameterRangeValue)field.CurrentValues[0]).StartValue;
						}
					}
					else if (((ParameterRangeValue)field.CurrentValues[0]).UpperBoundType != RangeBoundType.NoBound)
					{
						obj = ((ParameterRangeValue)field.CurrentValues[0]).EndValue;
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (field.ParameterValueKind != ParameterValueKind.TimeParameter)
				{
					string text = string.Empty;
					if (field.ParameterValueKind == ParameterValueKind.DateParameter || field.ParameterValueKind == ParameterValueKind.DateTimeParameter)
					{
						text = "readonly=\"readonly\"";
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					StringBuilder stringBuilder3 = new StringBuilder();
					if (obj != null)
					{
						stringBuilder2.Append(this.GetDisplayDiscreteValue(obj, field.ParameterValueKind, true));
						if (field.ParameterValueKind == ParameterValueKind.DateParameter || field.ParameterValueKind == ParameterValueKind.DateTimeParameter)
						{
							stringBuilder3.Append(string.Format(ParameterFieldsRenderer.SET_EDITABLE_TEXTBOX_DATE_VALUE, new object[]
							{
								this.FormName,
								paramName,
								suffix,
								stringBuilder2.ToString()
							}));
						}
					}
					stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_EDITABLE_TEXTBOX, new object[]
					{
						stringBuilder2.ToString(),
						paramName,
						suffix,
						this.GetTextBoxType(field),
						text,
						this.Enabled ? string.Empty : "disabled=\"disabled\"",
						this.CssClass,
						this.InputInlineStyle,
						stringBuilder3.ToString()
					}));
				}
				StringBuilder stringBuilder4 = new StringBuilder();
				if (field.ParameterValueKind == ParameterValueKind.DateParameter || field.ParameterValueKind == ParameterValueKind.DateTimeParameter)
				{
					stringBuilder4.Append(this.GetCalendarButton(paramName, suffix));
				}
				StringBuilder stringBuilder5 = new StringBuilder();
				if (field.ParameterValueKind == ParameterValueKind.TimeParameter || field.ParameterValueKind == ParameterValueKind.DateTimeParameter)
				{
					string str = "TimeTable_" + paramName + "_" + suffix;
					stringBuilder5.Append("<div ID=\"" + str + "\"></div>");
				}
				result = string.Format(ParameterFieldsRenderer.PARA_EDITABLES, new object[]
				{
					stringBuilder.ToString(),
					stringBuilder4.ToString(),
					stringBuilder5.ToString()
				});
			}
			return result;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x000380F4 File Offset: 0x000370F4
		private string GetDiscrete(ParameterField field, string paramName)
		{
			ParameterValueKind parameterValueKind = field.ParameterValueKind;
			string result;
			if (parameterValueKind == ParameterValueKind.BooleanParameter)
			{
				result = this.GetBooleanDropdown(field, paramName);
			}
			else
			{
				string editables = this.GetEditables(field, paramName, "DiscreteValue");
				string dropdown = this.GetDropdown(field, ParameterFieldsRenderer.PARA_DROPDOWN, paramName, "DiscreteValue", this.GetValueType(field));
				string text = string.Empty;
				if (field.EnableNullValue && field.DefaultValues.Count == 0)
				{
					string text2 = string.Format(ParameterFieldsRenderer.SETNULL_ONCLICK, new object[]
					{
						paramName,
						"DiscreteValue"
					});
					bool flag = this.CurrentValueIsNULL(field);
					text = string.Format(ParameterFieldsRenderer.PARA_SETNULL, new object[]
					{
						paramName,
						SharedSys.GetString("ID_NoValue"),
						text2,
						this.Enabled ? string.Empty : "disabled=\"disabled\"",
						this.CssClass,
						this.InputInlineStyle,
						flag ? "checked" : "",
						flag ? string.Format(ParameterFieldsRenderer.CALL_SETNULL_ONCLICK, new object[]
						{
							paramName,
							"DiscreteValue",
							this.FormName
						}) : ""
					});
				}
				string text3 = string.Empty;
				bool enableAllowMultipleValue = field.EnableAllowMultipleValue;
				if (enableAllowMultipleValue)
				{
					text3 = this.GetSelectButton(field, paramName);
				}
				result = string.Format(ParameterFieldsRenderer.PARA_DISCRETEELEMENT, new object[]
				{
					editables,
					dropdown,
					text,
					text3
				});
			}
			return result;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x000382A8 File Offset: 0x000372A8
		private string GetRange(ParameterField field, string paramName)
		{
			string lowerOptionsDropdown = this.GetLowerOptionsDropdown(field, paramName);
			string upperOptionsDropdown = this.GetUpperOptionsDropdown(field, paramName);
			string editables = this.GetEditables(field, paramName, "LowerBound");
			string editables2 = this.GetEditables(field, paramName, "UpperBound");
			string dropdown = this.GetDropdown(field, ParameterFieldsRenderer.PARA_DROPDOWN_LOWER, paramName, "LowerBound", this.GetValueType(field));
			string dropdown2 = this.GetDropdown(field, ParameterFieldsRenderer.PARA_DROPDOWN_UPPER, paramName, "UpperBound", this.GetValueType(field));
			string text = string.Empty;
			if (field.EnableNullValue && field.DefaultValues.Count == 0)
			{
				string text2 = string.Format(ParameterFieldsRenderer.SETNULL_ONCLICK, new object[]
				{
					paramName,
					"LowerBound"
				});
				text2 += string.Format(ParameterFieldsRenderer.SETNULL_ONCLICK, new object[]
				{
					paramName,
					"UpperBound"
				});
				bool flag = this.CurrentValueIsNULL(field);
				text = string.Format(ParameterFieldsRenderer.PARA_SETNULL, new object[]
				{
					paramName,
					SharedSys.GetString("ID_NoValue"),
					text2,
					this.Enabled ? string.Empty : "disabled=\"disabled\"",
					this.CssClass,
					this.InputInlineStyle,
					flag ? "checked" : "",
					flag ? string.Format(ParameterFieldsRenderer.CALL_SETNULL_ONCLICK, new object[]
					{
						paramName,
						"DiscreteValue",
						this.FormName
					}) : ""
				});
			}
			string text3 = string.Empty;
			if (field.EnableAllowMultipleValue)
			{
				text3 = this.GetRangeSelectButton(field, paramName);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_RANGEELEMENTLOWER, new object[]
			{
				lowerOptionsDropdown,
				editables,
				dropdown
			}));
			stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_RANGEELEMENTUPPER, new object[]
			{
				upperOptionsDropdown,
				editables2,
				dropdown2,
				text,
				text3
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x000384E4 File Offset: 0x000374E4
		private string GetListBoxCurrentValues(ParameterField field, string paramName)
		{
			if (paramName == null)
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < field.CurrentValues.Count; i++)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				ParameterValue parameterValue = field.CurrentValues[i];
				if (parameterValue.Kind == DiscreteOrRangeKind.DiscreteValue)
				{
					ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)parameterValue;
					if (parameterDiscreteValue == null)
					{
						break;
					}
					stringBuilder3.Append(this.GetDisplayDiscreteValue(parameterDiscreteValue, field.ParameterValueKind, false));
					stringBuilder2.Append(this.GetDisplayDiscreteText(field, parameterDiscreteValue, field.ParameterValueKind, false));
				}
				else if (parameterValue.Kind == DiscreteOrRangeKind.RangeValue)
				{
					ParameterRangeValue paramValue = (ParameterRangeValue)parameterValue;
					stringBuilder3.Append(this.GetDisplayRangeValue(paramValue, field.ParameterValueKind));
					stringBuilder2.Append(this.GetDisplayRangeText(paramValue, field.ParameterValueKind));
				}
				stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_OPTION, new object[]
				{
					stringBuilder3,
					stringBuilder2,
					string.Empty
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x00038628 File Offset: 0x00037628
		private string GetPromptElements(ParameterField field, string paramName)
		{
			string text = string.Empty;
			switch (field.DiscreteOrRangeKind)
			{
			case DiscreteOrRangeKind.DiscreteValue:
				text = this.GetDiscrete(field, paramName);
				break;
			case DiscreteOrRangeKind.RangeValue:
				text = this.GetRange(field, paramName);
				break;
			case DiscreteOrRangeKind.DiscreteAndRangeValue:
				text = this.GetRange(field, paramName);
				break;
			}
			string text2 = string.Empty;
			if (field.EnableAllowMultipleValue)
			{
				string format = string.Empty;
				string text3 = string.Empty;
				switch (this.RemoveButtonType)
				{
				case ButtonType.LinkButton:
					format = ParameterFieldsRenderer.REMOVE_LINKBUTTON;
					text3 = HttpUtility.HtmlEncode(this.RemoveText);
					goto IL_B9;
				case ButtonType.ImageButton:
					format = ParameterFieldsRenderer.REMOVE_IMAGEBUTTON;
					text3 = this.RemoveButtonImageURL;
					goto IL_B9;
				}
				format = ParameterFieldsRenderer.REMOVE_BUTTON;
				text3 = this.RemoveText;
				IL_B9:
				string text4 = string.Format(ParameterFieldsRenderer.REMOVE_FROM_LISTBOX, new object[]
				{
					paramName,
					this.FormName
				});
				string text5 = string.Format(format, new object[]
				{
					this.Enabled ? text4 : string.Empty,
					text3,
					this.Enabled ? string.Empty : "disabled=\"disabled\"",
					this.CssClass,
					this.InputInlineStyle
				});
				string listBoxCurrentValues = this.GetListBoxCurrentValues(field, paramName);
				text2 = string.Format(ParameterFieldsRenderer.PARA_LISTBOX, new object[]
				{
					paramName,
					text5,
					listBoxCurrentValues,
					this.Enabled ? string.Empty : "disabled=\"disabled\"",
					this.CssClass,
					this.InputInlineStyle
				});
			}
			return string.Format(ParameterFieldsRenderer.PARA_PROMPTELEMENTS, new object[]
			{
				text,
				text2,
				HttpUtility.HtmlEncode(this.ValueLabelText) + "&nbsp;",
				field.EnableAllowMultipleValue ? (HttpUtility.HtmlEncode(this.ParametersLabelText) + "&nbsp;") : string.Empty,
				this.LabelAlignment.ToString(),
				this.CssClass,
				this.InputInlineStyle,
				this.LabelInlineStyle
			});
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00038860 File Offset: 0x00037860
		public override void OnPreRender(object reportContent)
		{
			if (!(reportContent is ParameterFields))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportContent"));
			}
			ParameterFields parameterFields = (ParameterFields)reportContent;
			StringBuilder stringBuilder = new StringBuilder();
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this.WebControlRendered, "PARA_HEAD_1", string.Format(ParameterFieldsRenderer.PARA_HEAD_1, SharedUtils.GetClientCulture().NumberFormat.NumberDecimalSeparator, SharedUtils.GetClientCulture().NumberFormat.NumberGroupSeparator), false);
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this.WebControlRendered, "PARA_HEAD_21", this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/js/KeyDownEvent.js");
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this.WebControlRendered, "PARA_HEAD_22", this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/js/" + SharedSys.GetString("ID_StringsJSFileName"));
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this.WebControlRendered, "PARA_HEAD_23", this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/js/dt_param.js");
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this.WebControlRendered, "PARA_HEAD_24", this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/js/prompts_param.js");
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this.WebControlRendered, "PARA_HEAD_25", this.ResourceVirtualPath + "/CrystalReportWebFormViewer4/js/calendar_param.js");
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this.WebControlRendered, "PARA_HEAD_2", string.Format(ParameterFieldsRenderer.PARA_HEAD_2, new object[]
			{
				this.DrilldownPrefix,
				this.m_EventArgument,
				this.DrilldownSuffix,
				this.m_FormName
			}), false);
			for (int i = 0; i < parameterFields.Count; i++)
			{
				ParameterField parameterField = parameterFields[i];
				string text = ParameterFieldsRenderer.GetObjectName(parameterField) + i;
				if (parameterField.ParameterValueType == ParameterValueKind.DateTimeParameter || parameterField.ParameterValueType == ParameterValueKind.TimeParameter)
				{
					object currentValue = this.GetCurrentValue(parameterField);
					string text2 = "TIME_EDITABLES" + i;
					if (parameterField.DiscreteOrRangeKind.ToString() == "DiscreteValue")
					{
						string timeDropdowns = this.GetTimeDropdowns(currentValue, text, parameterField.DiscreteOrRangeKind.ToString());
						CrystalReportClientScriptManager.RegisterStartupScript(this.WebControlRendered, text2, timeDropdowns, false);
					}
					else
					{
						text2 += "LowerBound";
						string timeDropdowns = this.GetTimeDropdowns(currentValue, text, "LowerBound");
						CrystalReportClientScriptManager.RegisterStartupScript(this.WebControlRendered, text2, timeDropdowns, false);
						text2 += "UpperBound";
						string timeDropdowns2 = this.GetTimeDropdowns(currentValue, text, "UpperBound");
						CrystalReportClientScriptManager.RegisterStartupScript(this.WebControlRendered, text2, timeDropdowns2, false);
					}
				}
				stringBuilder.Append(string.Format(this.GetSetFunctionFormat(parameterField), new object[]
				{
					text,
					this.GetValueType(parameterField)
				}));
			}
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this.WebControlRendered, "PARA_HIDDENFORM_SCRIPT", string.Format(ParameterFieldsRenderer.PARA_HIDDENFORM_SCRIPT, stringBuilder), false);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00038B50 File Offset: 0x00037B50
		protected internal override void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			if (!(reportContent is ParameterFields))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportContent"));
			}
			ParameterFields parameterFields = (ParameterFields)reportContent;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			writer.Write(string.Format("<input name=\"{0}\" type=\"hidden\">\n", new object[]
			{
				this.m_ControlID
			}));
			StringBuilder stringBuilder3 = new StringBuilder();
			if (this.ShowHeader)
			{
				stringBuilder3.Append(string.Format(ParameterFieldsRenderer.HEADER, new object[]
				{
					SharedSys.GetString("ID_Prompt"),
					this.CssClass,
					this.InputInlineStyle
				}));
			}
			writer.Write(string.Format(ParameterFieldsRenderer.PARA_HEAD_3, new object[]
			{
				this.CssClass,
				this.InputInlineStyle,
				this.ShowHeader ? SharedSys.GetString("ID_Parameter") : string.Empty
			}));
			writer.Write("<TABLE CELLSPACING='0' CELLPADDING='0' style='");
			writer.Write(this.m_inlineStyle);
			writer.Write("'>");
			for (int i = 0; i < parameterFields.Count; i++)
			{
				ParameterField field = parameterFields[i];
				string text = ParameterFieldsRenderer.GetObjectName(field) + i;
				object[] args = new object[]
				{
					this.GetParameterHeading(field),
					this.GetSentence(field),
					this.GetPromptElements(field, text),
					this.CssClass,
					this.LabelInlineStyle
				};
				writer.Write(string.Format(ParameterFieldsRenderer.PARA_PROMPTENTRY, args));
				stringBuilder.Append(string.Format(ParameterFieldsRenderer.PARA_HIDDENFIELD, text));
				stringBuilder2.Append(string.Format(this.GetSetFunctionFormat(field), new object[]
				{
					text,
					this.GetValueType(field)
				}));
			}
			writer.Write(string.Format(ParameterFieldsRenderer.PARA_HIDDENFORM_HIDDENFIELDS, new object[]
			{
				stringBuilder
			}));
			if (this.SubmitVisible)
			{
				string format = string.Empty;
				string text2 = HttpUtility.HtmlEncode(this.SubmitText);
				string text3 = string.Empty;
				switch (this.SubmitButtonType)
				{
				case ButtonType.LinkButton:
					format = ParameterFieldsRenderer.PARA_SUBMIT_LINK_BUTTON;
					goto IL_28A;
				case ButtonType.ImageButton:
					format = ParameterFieldsRenderer.PARA_SUBMIT_IMAGE_BUTTON;
					text3 = this.SubmitButtonImageURL;
					goto IL_28A;
				}
				format = ParameterFieldsRenderer.PARA_SUBMIT;
				IL_28A:
				writer.Write(string.Format(format, new object[]
				{
					text2,
					this.Enabled ? string.Empty : "disabled=\"disabled\"",
					this.CssClass,
					this.InputInlineStyle,
					this.SubmitButtonAlignment.ToString(),
					this.Enabled ? ParameterFieldsRenderer.SUBMIT_VALUES : ParameterFieldsRenderer.DO_NOTHING,
					text3
				}));
			}
			writer.Write("</TABLE>");
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00038E70 File Offset: 0x00037E70
		public static string DEFAULT_ADD_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_Add");
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00038E8C File Offset: 0x00037E8C
		public static string DEFAULT_REMOVE_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_Remove");
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x00038EA8 File Offset: 0x00037EA8
		public static string DEFAULT_SUBMIT_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_SUBMIT");
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00038EC4 File Offset: 0x00037EC4
		public static string DEFAULT_VALUE_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_VALUE");
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00038EE0 File Offset: 0x00037EE0
		public static string DEFAULT_PARAMETERS_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_PARAMETERS");
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00038EFC File Offset: 0x00037EFC
		public void Init()
		{
			this.m_addText = ParameterFieldsRenderer.DEFAULT_ADD_TEXT;
			this.m_removeText = ParameterFieldsRenderer.DEFAULT_REMOVE_TEXT;
			this.m_SubmitText = ParameterFieldsRenderer.DEFAULT_SUBMIT_TEXT;
			this.m_valueLabelText = ParameterFieldsRenderer.DEFAULT_VALUE_TEXT;
			this.m_parametersLabelText = ParameterFieldsRenderer.DEFAULT_PARAMETERS_TEXT;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00038F38 File Offset: 0x00037F38
		private object GetCurrentValue(ParameterField field)
		{
			string a = field.DiscreteOrRangeKind.ToString();
			object result = null;
			if (!this.CurrentValueIsNULL(field) && !field.EnableAllowMultipleValue && field.CurrentValues.Count == 1)
			{
				if (a == "DiscreteValue")
				{
					result = ((ParameterDiscreteValue)field.CurrentValues[0]).Value;
				}
				else if (a == "LowerBound")
				{
					if (((ParameterRangeValue)field.CurrentValues[0]).LowerBoundType != RangeBoundType.NoBound)
					{
						result = ((ParameterRangeValue)field.CurrentValues[0]).StartValue;
					}
				}
				else if (((ParameterRangeValue)field.CurrentValues[0]).UpperBoundType != RangeBoundType.NoBound)
				{
					result = ((ParameterRangeValue)field.CurrentValues[0]).EndValue;
				}
			}
			return result;
		}

		// Token: 0x040012EE RID: 4846
		public const bool DEFAULT_SUBMIT_VISIBLE = true;

		// Token: 0x040012EF RID: 4847
		public const bool DEFAULT_SHOW_HEADER = false;

		// Token: 0x040012F0 RID: 4848
		public const HorizontalAlign DEFAULT_LABEL_ALIGNMENT = HorizontalAlign.Left;

		// Token: 0x040012F1 RID: 4849
		private const string DEF_TOOLBAR_IMAGE_PREFIX = "/CrystalReportWebFormViewer4/images/toolbar/";

		// Token: 0x040012F2 RID: 4850
		private const string DEF_JS_PREFIX = "/CrystalReportWebFormViewer4/js/";

		// Token: 0x040012F3 RID: 4851
		private const string DEF_HTML_PREFIX = "/CrystalReportWebFormViewer4/html/";

		// Token: 0x040012F4 RID: 4852
		private const string KEY_DOWN_EVENT_JS = "KeyDownEvent.js";

		// Token: 0x040012F5 RID: 4853
		private const string PROMPTS_PARAM_JS = "prompts_param.js";

		// Token: 0x040012F6 RID: 4854
		private const string CALENDAR_PARAM_JS = "calendar_param.js";

		// Token: 0x040012F7 RID: 4855
		private const string DT_PARAM_JS = "dt_param.js";

		// Token: 0x040012F8 RID: 4856
		private const string CR_NULL = "_crNULL_";

		// Token: 0x040012F9 RID: 4857
		private const string CR_EMPTY = "_crEMPTY_";

		// Token: 0x040012FA RID: 4858
		private const string CR_USE_VALUE = "_crUseValue_";

		// Token: 0x040012FB RID: 4859
		private const string DISCRETE = "DiscreteValue";

		// Token: 0x040012FC RID: 4860
		private const string LOWERBOUND = "LowerBound";

		// Token: 0x040012FD RID: 4861
		private const string UPPERBOUND = "UpperBound";

		// Token: 0x040012FE RID: 4862
		private const string DISABLED = "disabled=\"disabled\"";

		// Token: 0x040012FF RID: 4863
		private const string PARA_CTRID = "<input name=\"{0}\" type=\"hidden\">\n";

		// Token: 0x04001300 RID: 4864
		public static string PREPARE_SUBMIT = "prepareParameterSubmit()";

		// Token: 0x04001301 RID: 4865
		private bool m_SubmitVisible = true;

		// Token: 0x04001302 RID: 4866
		private string m_SubmitText = string.Empty;

		// Token: 0x04001303 RID: 4867
		private bool m_showHeader = false;

		// Token: 0x04001304 RID: 4868
		private HorizontalAlign m_labelAlignment = HorizontalAlign.Left;

		// Token: 0x04001305 RID: 4869
		private string m_valueLabelText = string.Empty;

		// Token: 0x04001306 RID: 4870
		private string m_parametersLabelText = string.Empty;

		// Token: 0x04001307 RID: 4871
		private string m_ResourceVirtualPath = string.Empty;

		// Token: 0x04001308 RID: 4872
		private string m_FormName = string.Empty;

		// Token: 0x04001309 RID: 4873
		private string m_EventArgument = string.Empty;

		// Token: 0x0400130A RID: 4874
		private string m_ControlID = string.Empty;

		// Token: 0x0400130B RID: 4875
		private static string PARAM_RANGE_SEPARATOR = "_crRANGE_";

		// Token: 0x0400130C RID: 4876
		private static string PARA_BOOLTYPEDROPDOWN = "<SELECT class=\"{4}\" style=\"margin-left:2px;{5}\" {3} name=\"{2}DiscreteValue\" onChange=\"return true;\" >          <!-- options -->\n          <option Value=\"-1\" {6}>{0}</option>\n          <option Value=\"0\" {7}>{1}</option>\n</SELECT>";

		// Token: 0x0400130D RID: 4877
		private static string HEADER = "<span class=\"{1}\" style=\"border-style:None;{2}\">{0}</span><br>\n<p><hr class=\"{1}\" style=\"border-style:None;{2}\">\n";

		// Token: 0x0400130E RID: 4878
		private static string PARA_HEAD_1 = "<script language=\"Javascript\">\nvar decimalSep =\"{0}\";\nvar groupSep = \"{1}\";\n</script>\n";

		// Token: 0x0400130F RID: 4879
		private static string PARA_HEAD_2 = "<script language=\"JavaScript\">\nfunction submitParameterValues()\n{{\n    if (prepareParameterSubmit())\n       {0}{1}{2};\n}}\nfunction " + ParameterFieldsRenderer.PREPARE_SUBMIT + "\n{{\n  var inform = document.getElementById(\"{3}\");\n  return setPromptValues ( inform ); \n}}\n</script>\n";

		// Token: 0x04001310 RID: 4880
		private static string PARA_HEAD_3 = "<p><span class=\"{0}\" style=\"border-style:None;{1}\">{2}</span><p>\n";

		// Token: 0x04001311 RID: 4881
		private static string PARA_HIDDENFORM_HIDDENFIELDS = "<!-- hidden fields -->\n{0}<!-- setting functions for each parameter -->\n";

		// Token: 0x04001312 RID: 4882
		private static string PARA_HIDDENFORM_SCRIPT = "<script>\nvar isAlreadySubmitted = false;\nfunction setPromptValues ( inform )\n{{\n{0}  if ( isAlreadySubmitted )\n    return false;\n  isAlreadySubmitted = true;\n  return true;\n}}\n</script>\n";

		// Token: 0x04001313 RID: 4883
		private static string DISABLED_PARA_DATEBUTTON = "<A HREF=\"javascript:doNothing()\" style=\"margin-left:2px;margin-right:2px\"> <IMG SRC=\"{0}calendar.gif\" BORDER=0></A>";

		// Token: 0x04001314 RID: 4884
		private static string PARA_DATEBUTTON = "<A style=\"margin-left:2px;margin-right:2px\" HREF=\"javascript:doNothing()\" onClick=\"DateTimeFormat=false;setDateField('{0}', '{1}', '{4}');top.newWin = window.open('{2}calendar.html','cal','resizable=yes,dependent=yes,width=230,height=240,screenX=200,screenY=300,titlebar=yes')\"><IMG ALT=\"{5}\" SRC=\"{3}calendar.gif\" BORDER=0></A>";

		// Token: 0x04001315 RID: 4885
		private static string PARA_EDITABLE_TEXTBOX = "<INPUT class=\"{6}\" style=\"border-style:Inset;border-width=2px;margin-left:2px;{7}\" {5} type=\"{3}\" name=\"{1}{2}\" value=\"{0}\" {4} Maxlength=\"255\" style=\"width:200px\"><INPUT {5} type=\"hidden\" name=\"{1}{2}Hidden\" value=\"{0}\" >";

		// Token: 0x04001316 RID: 4886
		private static string SET_EDITABLE_TEXTBOX_DATE_VALUE = "<script language=\"javascript\" >   document.forms[\"{0}\"].{1}{2}.value = NeutralDT2D(\"{3}\");</script>";

		// Token: 0x04001317 RID: 4887
		private static string PARA_EDITABLES = "{0}{1}<BR>{2}";

		// Token: 0x04001318 RID: 4888
		private static string PARA_DISCRETEELEMENT = "{0}{1}{2}{3}";

		// Token: 0x04001319 RID: 4889
		private static string TIME_EDITABLES = "<script language=\"javascript\" >document.getElementById(\"TimeTable_{0}_{1}\").innerHTML = CreateTimeEditables(\"{0}\", \"{1}\", {2}, \"{3}\", \"{4}\", {5}, {6}, {7});</script>";

		// Token: 0x0400131A RID: 4890
		private static string PARA_DROPDOWN = "<SELECT class=\"{5}\" style=\"margin-left:2px;{6}\" {4} name=\"{1}SelectValue\" onClick=\"setSelectedValue(this.form, '{1}SelectValue', '{1}DiscreteValue', '{2}', '{1}{3}')\" onChange=\"setSelectedValue(this.form, '{1}SelectValue', '{1}DiscreteValue', '{2}', '{1}{3}')\" >{0}</SELECT>";

		// Token: 0x0400131B RID: 4891
		private static string PARA_DROPDOWN_LOWER_OPTIONS = "<SELECT class=\"{3}\" style=\"margin-left:2px;{4}\" {2} name=\"{1}SelectLowerOptions\" >{0}</SELECT>";

		// Token: 0x0400131C RID: 4892
		private static string PARA_DROPDOWN_UPPER_OPTIONS = "<SELECT class=\"{3}\" style=\"margin-left:2px;{4}\" {2} name=\"{1}SelectUpperOptions\" >{0}</SELECT>";

		// Token: 0x0400131D RID: 4893
		private static string PARA_DROPDOWN_LOWER = "<SELECT class=\"{5}\" style=\"margin-left:2px;{6}\" {4} name=\"{1}SelectLowerBound\" onClick=\"setSelectedValue(this.form, '{1}SelectLowerBound', '{1}LowerBound', '{2}', '{1}{3}' )\" onChange=\"setSelectedValue(this.form, '{1}SelectLowerBound', '{1}LowerBound', '{2}', '{1}{3}')\" >{0}</SELECT>";

		// Token: 0x0400131E RID: 4894
		private static string PARA_DROPDOWN_UPPER = "<SELECT class=\"{5}\" style=\"margin-left:2px;{6}\" {4} name=\"{1}SelectUpperBound\" onClick=\"setSelectedValue(this.form, '{1}SelectUpperBound', '{1}UpperBound', '{2}', '{1}{3}')\" onChange=\"setSelectedValue(this.form, '{1}SelectUpperBound', '{1}UpperBound', '{2}', '{1}{3}')\" >{0}</SELECT>";

		// Token: 0x0400131F RID: 4895
		private static string PARA_HIDDENFIELD = "<INPUT TYPE=\"Hidden\" NAME=\"promptex-{0}\" VALUE=\"\">";

		// Token: 0x04001320 RID: 4896
		private static string REMOVE_FROM_LISTBOX = "onClick=\"removeFromListBox(document.forms['{1}'], '{0}');\"";

		// Token: 0x04001321 RID: 4897
		private static string REMOVE_BUTTON = "<input class=\"{3}\" style=\"border-style:Outset;border-width=2px;margin-left:2px;{4}\" {2} type=button value=\"{1}\" {0}>";

		// Token: 0x04001322 RID: 4898
		private static string REMOVE_LINKBUTTON = "<a class=\"{3}\" style=\"border-style:None;margin-left:2px;{4}\" {2} href=\"javascript:doNothing()\" {0} >{1}</a>";

		// Token: 0x04001323 RID: 4899
		private static string REMOVE_IMAGEBUTTON = "<a class=\"{3}\" style=\"border-style:None;margin-left:2px;{4}\" {2} href=\"javascript:doNothing()\" {0} ><IMG SRC=\"{1}\" BORDER=0></a>";

		// Token: 0x04001324 RID: 4900
		private static string GET_RANGEVALUE_DISPLAY = "<script language=\"javascript\">\n     document.write(GetRangeValueDisplayText({0}, \"{1}\", \"{2}\", \"{3}\"));</script>";

		// Token: 0x04001325 RID: 4901
		private static string PARA_LISTBOX = "<select class=\"{4}\" style=\"width:400;margin-left:2px;{5}\" {3} name=\"{0}ListBox\" size=\"6\" MULTIPLE>{2}</select>{1}";

		// Token: 0x04001326 RID: 4902
		private static string PARA_MULTIVALUESETTING = "  if(!setPromptMultipleValue(inform, \"{1}\", \"{0}\")) return false;\n";

		// Token: 0x04001327 RID: 4903
		private static string SET_DT_DISPLAY_TEXT = "<script language=\"javascript\">     document.write(NeutralDT2D(\"{0}\"));</script>";

		// Token: 0x04001328 RID: 4904
		private static string PARA_OPTION = "<option Value=\"{0}\" {2}>{1}</option>";

		// Token: 0x04001329 RID: 4905
		private static string PARA_PROMPTELEMENTS = "  <TR style=\"padding-top:2px\"><TD align=\"{4}\" valign=\"top\" wrap=\"nowrap\" style=\"padding-top:4px\"> <span class=\"{5}\" style=\"border-style:None;{7}\"> {2}  </span> </TD>\n      <TD wrap=\"nowrap\">{0}</TD>\n  </TR> \n  <TR style=\"padding-top:2px\"><TD align=\"{4}\" valign=\"top\" wrap=\"nowrap\" style=\"padding-top:4px;word-break:keep-all\"> <span class=\"{5}\" style=\"border-style:None;{7}\"> {3} </span> </TD>\n      <TD wrap=\"nowrap\">{1}</TD></TR> \n";

		// Token: 0x0400132A RID: 4906
		private static string PARA_RANGESENTENCE = "<TR><TD colspan='2' wrap=\"nowrap\"> <span class=\"{1}\" style=\"border-style:None;{2}\"> {0} </span> </TD></TR>\n";

		// Token: 0x0400132B RID: 4907
		private static string PARA_PROMPTENTRY = "  <TR><TD colspan='2' wrap=\"nowrap\"> <span class=\"{3}\" style=\"border-style:None;{4}\"> {0} </span> </TD></TR>\n{1}{2} <TR><TD wrap=\"nowrap\" height='15' colspan='2'></TD></TR>";

		// Token: 0x0400132C RID: 4908
		private static string PARA_RANGEELEMENTLOWER = " <table border=0 cellspacing=0 cellpadding=0>\n      <!--Lower Range Element-->      <TR><td VALIGN=TOP>{0}</td><td VALIGN=TOP>{1}</td><td VALIGN=TOP>{2}</td><td></td><td></td></tr>";

		// Token: 0x0400132D RID: 4909
		private static string PARA_RANGEELEMENTUPPER = "      <!--Upper Range Element-->      <TR><td VALIGN=TOP>{0}</td><td VALIGN=TOP>{1}</td><td VALIGN=TOP>{2}</td><td VALIGN=TOP>{3}</td><td VALIGN=TOP>{4}</td></tr></table>";

		// Token: 0x0400132E RID: 4910
		private static string DISCRETERANGESELECTBUTTON_EVENTHANDLER = "onclick=\"addPromptDiscreteRangeValue(document.forms['{0}'], '{1}', '{2}');\"";

		// Token: 0x0400132F RID: 4911
		private static string RANGESELECTBUTTON_EVENTHANDLER = "onclick=\"addPromptRangeValue(document.forms['{0}'], '{1}', '{2}');\"";

		// Token: 0x04001330 RID: 4912
		private static string SELECTBUTTON_EVENTHANDLER = "onclick=\"addPromptDiscreteValue(document.forms['{0}'], '{1}', '{2}');\"";

		// Token: 0x04001331 RID: 4913
		private static string PARA_SELECTBUTTON = "<input class=\"{2}\" style=\"margin-left:2px;border-style:Outset;border-width=2px;{3}\" {1} type=button value=\"{0}\" {4}>";

		// Token: 0x04001332 RID: 4914
		private static string PARA_SELECTLINKBUTTON = "<a class=\"{2}\" style=\"margin-left:2px;border-style:None;{3}\" {1} href=\"javascript:doNothing();\" {4}>{0}</a>";

		// Token: 0x04001333 RID: 4915
		private static string PARA_SELECTIMAGEBUTTON = "<a class=\"{2}\" style=\"margin-left:2px;border-style:None;{3}\" {1} href=\"javascript:doNothing();\" {4}><IMG SRC=\"{0}\" BORDER=0></a>";

		// Token: 0x04001334 RID: 4916
		private static string SETNULL_ONCLICK = "clickSetNullCheckBox(this.form, '{0}', '{1}');";

		// Token: 0x04001335 RID: 4917
		private static string CALL_SETNULL_ONCLICK = "<script language=\"javascript\">\n    clickSetNullCheckBox(this.document.forms[\"{2}\"], '{0}', '{1}');\n</script>";

		// Token: 0x04001336 RID: 4918
		private static string PARA_SETNULL = "<input class=\"{4}\" style=\"margin-left:2px;border-style:None;{5}\" {3} type=\"CHECKBOX\" name=\"{0}NULL\"  {6} value=\"ON\" onclick=\"{2}\">{1} \n {7}\n";

		// Token: 0x04001337 RID: 4919
		private static string PARA_SINGLERANGESETTING = "  if(!setPromptRangeValue(inform, \"{1}\", \"{0}\")) return false;\n";

		// Token: 0x04001338 RID: 4920
		private static string PARA_SINGLEVALUESETTING = "  if(!setPromptSingleValue(inform, \"{1}\",\"{0}\")) return false;\n";

		// Token: 0x04001339 RID: 4921
		private static string SUBMIT_VALUES = "submitParameterValues()";

		// Token: 0x0400133A RID: 4922
		private static string DO_NOTHING = "doNothing()";

		// Token: 0x0400133B RID: 4923
		private static string PARA_SUBMIT = "  <tr><td></td><td align='{4}'>\n    <INPUT class=\"{2}\" style=\"border-style:Outset;border-width=2px;margin-left:2px;{3}\" {1} align=\"center\" type=\"button\" value=\"{0}\" onClick=\"javascript:{5}\">\n  </td></tr>\n";

		// Token: 0x0400133C RID: 4924
		private static string PARA_SUBMIT_LINK_BUTTON = "  <tr><td></td><td align='{4}'>\n    <a class=\"{2}\" style=\"border-style:None;margin-left:2px;{3}\" href=\"javascript:{5}\" {1} align=\"center\" >{0}</a>  </td></tr>\n";

		// Token: 0x0400133D RID: 4925
		private static string PARA_SUBMIT_IMAGE_BUTTON = "  <tr><td></td><td align='{4}'>\n    <input class=\"{2}\" style=\"border-style:None;margin-left:2px;{3}\" {1} type=\"image\" alt=\"{0}\" src=\"{6}\" onclick=\"javascript:{5}\" >  </td></tr>\n";

		// Token: 0x0400133E RID: 4926
		private bool m_enabled = true;

		// Token: 0x0400133F RID: 4927
		private string m_cssClass = string.Empty;

		// Token: 0x04001340 RID: 4928
		private string m_inlineStyle = string.Empty;

		// Token: 0x04001341 RID: 4929
		private string m_inputInlineStyle = string.Empty;

		// Token: 0x04001342 RID: 4930
		private string m_labelInlineStyle = string.Empty;

		// Token: 0x04001343 RID: 4931
		private string m_addText = string.Empty;

		// Token: 0x04001344 RID: 4932
		private string m_removeText = string.Empty;

		// Token: 0x04001345 RID: 4933
		private string m_addButtonImageURL = string.Empty;

		// Token: 0x04001346 RID: 4934
		private string m_removeButtonImageURL = string.Empty;

		// Token: 0x04001347 RID: 4935
		private string m_submitButtonImageURL = string.Empty;

		// Token: 0x04001348 RID: 4936
		private ButtonType m_addButtonType = ButtonType.Button;

		// Token: 0x04001349 RID: 4937
		private ButtonType m_removeButtonType = ButtonType.Button;

		// Token: 0x0400134A RID: 4938
		private ButtonType m_submitButtonType = ButtonType.Button;

		// Token: 0x0400134B RID: 4939
		private HorizontalAlign m_SubmitButtonAlignment = HorizontalAlign.Right;
	}
}
