using System;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000071 RID: 113
	internal class FieldConverter
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x00013B80 File Offset: 0x00012B80
		public static FieldKind EROMFieldKindToDNETFieldKind(CrFieldKindEnum eFieldKind)
		{
			FieldKind fieldKind = FieldConverter.sm_dnetFieldKinds[eFieldKind];
			if (fieldKind < (FieldKind)0)
			{
				throw new NotSupportedException();
			}
			return fieldKind;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00013BB0 File Offset: 0x00012BB0
		public static CrFieldKindEnum DNETFieldKindToDNETFieldKind(FieldKind eFieldKind)
		{
			CrFieldKindEnum crFieldKindEnum = FieldConverter.sm_eromFieldKinds[(int)eFieldKind];
			if (crFieldKindEnum < 0)
			{
				throw new NotSupportedException();
			}
			return crFieldKindEnum;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00013BE0 File Offset: 0x00012BE0
		public static FieldValueType EROMFieldValueTypeToDNETFieldValueType(CrFieldValueTypeEnum eFieldValueType)
		{
			FieldValueType result;
			if (eFieldValueType == 255)
			{
				result = FieldValueType.UnknownField;
			}
			else
			{
				FieldValueType fieldValueType = FieldConverter.sm_dnetFieldValueTypes[eFieldValueType];
				if (fieldValueType < FieldValueType.Int8sField)
				{
					throw new NotSupportedException();
				}
				result = fieldValueType;
			}
			return result;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00013C28 File Offset: 0x00012C28
		public static CrFieldValueTypeEnum DNETFieldValueTypeToEROMFieldValueType(FieldValueType eFieldValueType)
		{
			CrFieldValueTypeEnum result;
			if (eFieldValueType == FieldValueType.UnknownField)
			{
				result = 255;
			}
			else if (eFieldValueType == FieldValueType.SameAsInputField)
			{
				result = 25;
			}
			else
			{
				CrFieldValueTypeEnum crFieldValueTypeEnum = FieldConverter.sm_eromFieldValueTypes[(int)eFieldValueType];
				if (crFieldValueTypeEnum < 0)
				{
					throw new NotSupportedException();
				}
				result = crFieldValueTypeEnum;
			}
			return result;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00013C84 File Offset: 0x00012C84
		public static SpecialVarType EROMSpecialFieldTypeToDNETSpecialVarType(CrSpecialFieldTypeEnum eSpecialFieldType)
		{
			SpecialVarType specialVarType = FieldConverter.sm_dnetSpecialVarTypes[eSpecialFieldType];
			if (specialVarType < SpecialVarType.PrintDate)
			{
				throw new NotSupportedException();
			}
			return specialVarType;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00013CB4 File Offset: 0x00012CB4
		public static CrSpecialFieldTypeEnum DNETSpecialVarTypeToEROMSpecialFieldType(SpecialVarType eSpecialVarType)
		{
			return FieldConverter.sm_eromSpecialFieldTypes[(int)eSpecialVarType];
		}

		// Token: 0x04000168 RID: 360
		protected static CrFieldKindEnum[] sm_eromFieldKinds = new CrFieldKindEnum[]
		{
			-1,
			1,
			2,
			5,
			4,
			6,
			3,
			7,
			2
		};

		// Token: 0x04000169 RID: 361
		protected static FieldKind[] sm_dnetFieldKinds = new FieldKind[]
		{
			(FieldKind)(-1),
			FieldKind.DatabaseField,
			FieldKind.FormulaField,
			FieldKind.ParameterField,
			FieldKind.SpecialVarField,
			FieldKind.SummaryField,
			FieldKind.GroupNameField,
			FieldKind.RunningTotalField
		};

		// Token: 0x0400016A RID: 362
		private static CrFieldValueTypeEnum[] sm_eromFieldValueTypes = new CrFieldValueTypeEnum[]
		{
			default(CrFieldValueTypeEnum),
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			-1,
			-1,
			-1,
			-1,
			20,
			21,
			22,
			23,
			24
		};

		// Token: 0x0400016B RID: 363
		private static FieldValueType[] sm_dnetFieldValueTypes = new FieldValueType[]
		{
			FieldValueType.Int8sField,
			FieldValueType.Int8uField,
			FieldValueType.Int16sField,
			FieldValueType.Int16uField,
			FieldValueType.Int32sField,
			FieldValueType.Int32uField,
			FieldValueType.NumberField,
			FieldValueType.CurrencyField,
			FieldValueType.BooleanField,
			FieldValueType.DateField,
			FieldValueType.TimeField,
			FieldValueType.StringField,
			FieldValueType.TransientMemoField,
			FieldValueType.PersistentMemoField,
			FieldValueType.BlobField,
			FieldValueType.DateTimeField,
			(FieldValueType)(-1),
			(FieldValueType)(-1),
			(FieldValueType)(-1),
			(FieldValueType)(-1),
			FieldValueType.BitmapField,
			FieldValueType.IconField,
			FieldValueType.PictureField,
			FieldValueType.OleField,
			FieldValueType.ChartField,
			FieldValueType.SameAsInputField
		};

		// Token: 0x0400016C RID: 364
		private static CrSpecialFieldTypeEnum[] sm_eromSpecialFieldTypes = new CrSpecialFieldTypeEnum[]
		{
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12,
			13,
			14,
			15,
			16,
			17,
			18,
			19
		};

		// Token: 0x0400016D RID: 365
		private static SpecialVarType[] sm_dnetSpecialVarTypes = new SpecialVarType[]
		{
			(SpecialVarType)(-1),
			(SpecialVarType)(-1),
			SpecialVarType.PrintDate,
			SpecialVarType.PrintTime,
			SpecialVarType.ModificationDate,
			SpecialVarType.ModificationTime,
			SpecialVarType.DataDate,
			SpecialVarType.DataTime,
			SpecialVarType.RecordNumber,
			SpecialVarType.PageNumber,
			SpecialVarType.GroupNumber,
			SpecialVarType.TotalPageCount,
			SpecialVarType.ReportTitle,
			SpecialVarType.ReportComments,
			SpecialVarType.RecordSelection,
			SpecialVarType.GroupSelection,
			SpecialVarType.Filename,
			SpecialVarType.FileAuthor,
			SpecialVarType.FileCreationDate,
			SpecialVarType.PageNofM,
			(SpecialVarType)(-1),
			(SpecialVarType)(-1)
		};
	}
}
