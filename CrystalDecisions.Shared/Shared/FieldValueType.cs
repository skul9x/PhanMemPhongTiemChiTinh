using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000106 RID: 262
	[CLSCompliant(true)]
	public enum FieldValueType
	{
		// Token: 0x04000C99 RID: 3225
		Int8sField,
		// Token: 0x04000C9A RID: 3226
		Int8uField,
		// Token: 0x04000C9B RID: 3227
		Int16sField,
		// Token: 0x04000C9C RID: 3228
		Int16uField,
		// Token: 0x04000C9D RID: 3229
		Int32sField,
		// Token: 0x04000C9E RID: 3230
		Int32uField,
		// Token: 0x04000C9F RID: 3231
		NumberField,
		// Token: 0x04000CA0 RID: 3232
		CurrencyField,
		// Token: 0x04000CA1 RID: 3233
		BooleanField,
		// Token: 0x04000CA2 RID: 3234
		DateField,
		// Token: 0x04000CA3 RID: 3235
		TimeField,
		// Token: 0x04000CA4 RID: 3236
		StringField,
		// Token: 0x04000CA5 RID: 3237
		TransientMemoField,
		// Token: 0x04000CA6 RID: 3238
		PersistentMemoField,
		// Token: 0x04000CA7 RID: 3239
		BlobField,
		// Token: 0x04000CA8 RID: 3240
		DateTimeField,
		// Token: 0x04000CA9 RID: 3241
		BitmapField = 20,
		// Token: 0x04000CAA RID: 3242
		IconField,
		// Token: 0x04000CAB RID: 3243
		PictureField,
		// Token: 0x04000CAC RID: 3244
		OleField,
		// Token: 0x04000CAD RID: 3245
		ChartField,
		// Token: 0x04000CAE RID: 3246
		SameAsInputField = 250,
		// Token: 0x04000CAF RID: 3247
		UnknownField = 255
	}
}
