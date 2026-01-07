using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Constants module contains miscellaneous constants. These constants can be used anywhere in your code.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200001D RID: 29
	[StandardModule]
	public sealed class Constants
	{
		/// <summary>
		///               Represents the object error number. User-defined error numbers should be greater than this value.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000055 RID: 85
		public const int vbObjectError = -2147221504;

		/// <summary>
		///               Represents a carriage-return character combined with a linefeed character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000056 RID: 86
		public const string vbCrLf = "\r\n";

		/// <summary>
		///               Represents a newline character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000057 RID: 87
		public const string vbNewLine = "\r\n";

		/// <summary>
		///               Represents a carriage-return character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000058 RID: 88
		public const string vbCr = "\r";

		/// <summary>
		///               Represents a linefeed character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000059 RID: 89
		public const string vbLf = "\n";

		/// <summary>
		///               Represents a backspace character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005A RID: 90
		public const string vbBack = "\b";

		/// <summary>
		///               Represents a form-feed character for print functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005B RID: 91
		public const string vbFormFeed = "\f";

		/// <summary>
		///               Represents a tab character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005C RID: 92
		public const string vbTab = "\t";

		/// <summary>
		///               Represents a carriage-return character for print functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005D RID: 93
		public const string vbVerticalTab = "\v";

		/// <summary>
		///               Represents a null character for print and display functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005E RID: 94
		public const string vbNullChar = "\0";

		/// <summary>
		///               Represents a zero-length string for print and display functions, and for calling external procedures.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400005F RID: 95
		public const string vbNullString = null;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000060 RID: 96
		public const AppWinStyle vbHide = AppWinStyle.Hide;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000061 RID: 97
		public const AppWinStyle vbNormalFocus = AppWinStyle.NormalFocus;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000062 RID: 98
		public const AppWinStyle vbMinimizedFocus = AppWinStyle.MinimizedFocus;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000063 RID: 99
		public const AppWinStyle vbMaximizedFocus = AppWinStyle.MaximizedFocus;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000064 RID: 100
		public const AppWinStyle vbNormalNoFocus = AppWinStyle.NormalNoFocus;

		/// <summary>
		///               Indicates the window style to use for the invoked program when calling the Shell function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000065 RID: 101
		public const AppWinStyle vbMinimizedNoFocus = AppWinStyle.MinimizedNoFocus;

		/// <summary>
		///               Indicates the type of procedure being invoked when calling the CallByName function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000066 RID: 102
		public const CallType vbMethod = CallType.Method;

		/// <summary>
		///               Indicates the type of procedure being invoked when calling the CallByName function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000067 RID: 103
		public const CallType vbGet = CallType.Get;

		/// <summary>
		///               Indicates the type of procedure being invoked when calling the CallByName function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000068 RID: 104
		public const CallType vbLet = CallType.Let;

		/// <summary>
		///               Indicates the type of procedure being invoked when calling the CallByName function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000069 RID: 105
		public const CallType vbSet = CallType.Set;

		/// <summary>
		///               Indicates how to compare strings when calling comparison functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006A RID: 106
		public const CompareMethod vbBinaryCompare = CompareMethod.Binary;

		/// <summary>
		///               Indicates how to compare strings when calling comparison functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006B RID: 107
		public const CompareMethod vbTextCompare = CompareMethod.Text;

		/// <summary>
		///               Indicates how to display dates when calling the FormatDateTime function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006C RID: 108
		public const DateFormat vbGeneralDate = DateFormat.GeneralDate;

		/// <summary>
		///               Indicates how to display dates when calling the FormatDateTime function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006D RID: 109
		public const DateFormat vbLongDate = DateFormat.LongDate;

		/// <summary>
		///               Indicates how to display dates when calling the FormatDateTime function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006E RID: 110
		public const DateFormat vbShortDate = DateFormat.ShortDate;

		/// <summary>
		///               Indicates how to display dates when calling the FormatDateTime function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400006F RID: 111
		public const DateFormat vbLongTime = DateFormat.LongTime;

		/// <summary>
		///               Indicates how to display dates when calling the FormatDateTime function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000070 RID: 112
		public const DateFormat vbShortTime = DateFormat.ShortTime;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000071 RID: 113
		public const FirstDayOfWeek vbUseSystemDayOfWeek = FirstDayOfWeek.System;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000072 RID: 114
		public const FirstDayOfWeek vbSunday = FirstDayOfWeek.Sunday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000073 RID: 115
		public const FirstDayOfWeek vbMonday = FirstDayOfWeek.Monday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000074 RID: 116
		public const FirstDayOfWeek vbTuesday = FirstDayOfWeek.Tuesday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000075 RID: 117
		public const FirstDayOfWeek vbWednesday = FirstDayOfWeek.Wednesday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000076 RID: 118
		public const FirstDayOfWeek vbThursday = FirstDayOfWeek.Thursday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000077 RID: 119
		public const FirstDayOfWeek vbFriday = FirstDayOfWeek.Friday;

		/// <summary>
		///               Indicates the first day of the week to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000078 RID: 120
		public const FirstDayOfWeek vbSaturday = FirstDayOfWeek.Saturday;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000079 RID: 121
		public const FileAttribute vbNormal = FileAttribute.Normal;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007A RID: 122
		public const FileAttribute vbReadOnly = FileAttribute.ReadOnly;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007B RID: 123
		public const FileAttribute vbHidden = FileAttribute.Hidden;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007C RID: 124
		public const FileAttribute vbSystem = FileAttribute.System;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007D RID: 125
		public const FileAttribute vbVolume = FileAttribute.Volume;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007E RID: 126
		public const FileAttribute vbDirectory = FileAttribute.Directory;

		/// <summary>
		///               Indicates the file attributes to use when calling file-access functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400007F RID: 127
		public const FileAttribute vbArchive = FileAttribute.Archive;

		/// <summary>
		///               Indicates the first week of the year to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000080 RID: 128
		public const FirstWeekOfYear vbUseSystem = FirstWeekOfYear.System;

		/// <summary>
		///               Indicates the first week of the year to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000081 RID: 129
		public const FirstWeekOfYear vbFirstJan1 = FirstWeekOfYear.Jan1;

		/// <summary>
		///               Indicates the first week of the year to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000082 RID: 130
		public const FirstWeekOfYear vbFirstFourDays = FirstWeekOfYear.FirstFourDays;

		/// <summary>
		///               Indicates the first week of the year to use when calling date-related functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000083 RID: 131
		public const FirstWeekOfYear vbFirstFullWeek = FirstWeekOfYear.FirstFullWeek;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000084 RID: 132
		public const VbStrConv vbUpperCase = VbStrConv.Uppercase;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000085 RID: 133
		public const VbStrConv vbLowerCase = VbStrConv.Lowercase;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000086 RID: 134
		public const VbStrConv vbProperCase = VbStrConv.ProperCase;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000087 RID: 135
		public const VbStrConv vbWide = VbStrConv.Wide;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000088 RID: 136
		public const VbStrConv vbNarrow = VbStrConv.Narrow;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000089 RID: 137
		public const VbStrConv vbKatakana = VbStrConv.Katakana;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008A RID: 138
		public const VbStrConv vbHiragana = VbStrConv.Hiragana;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008B RID: 139
		public const VbStrConv vbSimplifiedChinese = VbStrConv.SimplifiedChinese;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008C RID: 140
		public const VbStrConv vbTraditionalChinese = VbStrConv.TraditionalChinese;

		/// <summary>
		///               Indicates which type of conversion to perform when calling the StrConv function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008D RID: 141
		public const VbStrConv vbLinguisticCasing = VbStrConv.LinguisticCasing;

		/// <summary>
		///               Indicates a Boolean value or whether the default should be used when calling number-formatting functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008E RID: 142
		public const TriState vbUseDefault = TriState.UseDefault;

		/// <summary>
		///               Indicates a Boolean value or whether the default should be used when calling number-formatting functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400008F RID: 143
		public const TriState vbTrue = TriState.True;

		/// <summary>
		///               Indicates a Boolean value or whether the default should be used when calling number-formatting functions.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000090 RID: 144
		public const TriState vbFalse = TriState.False;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000091 RID: 145
		public const VariantType vbEmpty = VariantType.Empty;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000092 RID: 146
		public const VariantType vbNull = VariantType.Null;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000093 RID: 147
		public const VariantType vbInteger = VariantType.Integer;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000094 RID: 148
		public const VariantType vbLong = VariantType.Long;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000095 RID: 149
		public const VariantType vbSingle = VariantType.Single;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000096 RID: 150
		public const VariantType vbDouble = VariantType.Double;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000097 RID: 151
		public const VariantType vbCurrency = VariantType.Currency;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000098 RID: 152
		public const VariantType vbDate = VariantType.Date;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04000099 RID: 153
		public const VariantType vbString = VariantType.String;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009A RID: 154
		public const VariantType vbObject = VariantType.Object;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009B RID: 155
		public const VariantType vbBoolean = VariantType.Boolean;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009C RID: 156
		public const VariantType vbVariant = VariantType.Variant;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009D RID: 157
		public const VariantType vbDecimal = VariantType.Decimal;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009E RID: 158
		public const VariantType vbByte = VariantType.Byte;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0400009F RID: 159
		public const VariantType vbUserDefinedType = VariantType.UserDefinedType;

		/// <summary>
		///               Indicates the type of a variant object, returned by the VarType function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A0 RID: 160
		public const VariantType vbArray = VariantType.Array;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A1 RID: 161
		public const MsgBoxResult vbOK = MsgBoxResult.Ok;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A2 RID: 162
		public const MsgBoxResult vbCancel = MsgBoxResult.Cancel;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A3 RID: 163
		public const MsgBoxResult vbAbort = MsgBoxResult.Abort;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A4 RID: 164
		public const MsgBoxResult vbRetry = MsgBoxResult.Retry;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A5 RID: 165
		public const MsgBoxResult vbIgnore = MsgBoxResult.Ignore;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A6 RID: 166
		public const MsgBoxResult vbYes = MsgBoxResult.Yes;

		/// <summary>
		///               Indicates which button was pressed on a message box, returned by the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A7 RID: 167
		public const MsgBoxResult vbNo = MsgBoxResult.No;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A8 RID: 168
		public const MsgBoxStyle vbOKOnly = MsgBoxStyle.OkOnly;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000A9 RID: 169
		public const MsgBoxStyle vbOKCancel = MsgBoxStyle.OkCancel;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AA RID: 170
		public const MsgBoxStyle vbAbortRetryIgnore = MsgBoxStyle.AbortRetryIgnore;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AB RID: 171
		public const MsgBoxStyle vbYesNoCancel = MsgBoxStyle.YesNoCancel;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AC RID: 172
		public const MsgBoxStyle vbYesNo = MsgBoxStyle.YesNo;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AD RID: 173
		public const MsgBoxStyle vbRetryCancel = MsgBoxStyle.RetryCancel;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AE RID: 174
		public const MsgBoxStyle vbCritical = MsgBoxStyle.Critical;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000AF RID: 175
		public const MsgBoxStyle vbQuestion = MsgBoxStyle.Question;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B0 RID: 176
		public const MsgBoxStyle vbExclamation = MsgBoxStyle.Exclamation;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B1 RID: 177
		public const MsgBoxStyle vbInformation = MsgBoxStyle.Information;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B2 RID: 178
		public const MsgBoxStyle vbDefaultButton1 = MsgBoxStyle.OkOnly;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B3 RID: 179
		public const MsgBoxStyle vbDefaultButton2 = MsgBoxStyle.DefaultButton2;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B4 RID: 180
		public const MsgBoxStyle vbDefaultButton3 = MsgBoxStyle.DefaultButton3;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B5 RID: 181
		public const MsgBoxStyle vbApplicationModal = MsgBoxStyle.OkOnly;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B6 RID: 182
		public const MsgBoxStyle vbSystemModal = MsgBoxStyle.SystemModal;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B7 RID: 183
		public const MsgBoxStyle vbMsgBoxHelp = MsgBoxStyle.MsgBoxHelp;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B8 RID: 184
		public const MsgBoxStyle vbMsgBoxRight = MsgBoxStyle.MsgBoxRight;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000B9 RID: 185
		public const MsgBoxStyle vbMsgBoxRtlReading = MsgBoxStyle.MsgBoxRtlReading;

		/// <summary>
		///               Indicates which buttons to display when calling the MsgBox function.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040000BA RID: 186
		public const MsgBoxStyle vbMsgBoxSetForeground = MsgBoxStyle.MsgBoxSetForeground;
	}
}
