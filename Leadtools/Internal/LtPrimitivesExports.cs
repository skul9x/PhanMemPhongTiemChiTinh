using System;

namespace Leadtools.Internal
{
	// Token: 0x020002F5 RID: 757
	internal static class LtPrimitivesExports
	{
		// Token: 0x06000C3D RID: 3133 RVA: 0x0001DB5C File Offset: 0x0001CF5C
		public unsafe static void L_Point_Make(tagPOINT* point, int x, int y)
		{
			<Module>.L_Point_Make(point, x, y);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0001DB74 File Offset: 0x0001CF74
		public unsafe static void L_Point_Empty(tagPOINT* point)
		{
			<Module>.L_Point_Empty(point);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0001DB88 File Offset: 0x0001CF88
		public unsafe static int L_Point_IsEmpty(tagPOINT* point)
		{
			return <Module>.L_Point_IsEmpty(point);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0001DB9C File Offset: 0x0001CF9C
		public unsafe static int L_Point_IsEqual(tagPOINT* point1, tagPOINT* point2)
		{
			return <Module>.L_Point_IsEqual(point1, point2);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0001DBB0 File Offset: 0x0001CFB0
		public unsafe static void L_Point_ToPointD(tagPOINT* point, L_POINTD* result)
		{
			<Module>.L_Point_ToPointD(point, result);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0001DBC4 File Offset: 0x0001CFC4
		public unsafe static void L_Size_Make(tagSIZE* size, int width, int height)
		{
			<Module>.L_Size_Make(size, width, height);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0001DBDC File Offset: 0x0001CFDC
		public unsafe static void L_Size_Empty(tagSIZE* size)
		{
			<Module>.L_Size_Empty(size);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0001DBF0 File Offset: 0x0001CFF0
		public unsafe static int L_Size_IsEmpty(tagSIZE* size)
		{
			return <Module>.L_Size_IsEmpty(size);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0001DC04 File Offset: 0x0001D004
		public unsafe static int L_Size_IsEqual(tagSIZE* size1, tagSIZE* size2)
		{
			return <Module>.L_Size_IsEqual(size1, size2);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0001DC18 File Offset: 0x0001D018
		public unsafe static void L_Size_ToSizeD(tagSIZE* size, L_SIZED* result)
		{
			<Module>.L_Size_ToSizeD(size, result);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0001DC2C File Offset: 0x0001D02C
		public unsafe static void L_Rect_Make(tagRECT* rect, int x, int y, int width, int height)
		{
			<Module>.L_Rect_Make(rect, x, y, width, height);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0001DC44 File Offset: 0x0001D044
		public unsafe static void L_Rect_FromLTRB(tagRECT* rect, int left, int top, int right, int bottom)
		{
			<Module>.L_Rect_FromLTRB(rect, left, top, right, bottom);
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0001DC5C File Offset: 0x0001D05C
		public unsafe static void L_Rect_Empty(tagRECT* rect)
		{
			<Module>.L_Rect_Empty(rect);
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0001DC70 File Offset: 0x0001D070
		public unsafe static int L_Rect_IsEmpty(tagRECT* rect)
		{
			return <Module>.L_Rect_IsEmpty(rect);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0001DC84 File Offset: 0x0001D084
		public unsafe static int L_Rect_IsEqual(tagRECT* rect1, tagRECT* rect2)
		{
			return <Module>.L_Rect_IsEqual(rect1, rect2);
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001DC98 File Offset: 0x0001D098
		public unsafe static int L_Rect_Width(tagRECT* rect)
		{
			return <Module>.L_Rect_Width(rect);
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001DCAC File Offset: 0x0001D0AC
		public unsafe static int L_Rect_Height(tagRECT* rect)
		{
			return <Module>.L_Rect_Height(rect);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0001DCC0 File Offset: 0x0001D0C0
		public unsafe static void L_Rect_TopLeft(tagRECT* rect, tagPOINT* point)
		{
			<Module>.L_Rect_TopLeft(rect, point);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0001DCD4 File Offset: 0x0001D0D4
		public unsafe static void L_Rect_TopRight(tagRECT* rect, tagPOINT* point)
		{
			<Module>.L_Rect_TopRight(rect, point);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0001DCE8 File Offset: 0x0001D0E8
		public unsafe static void L_Rect_BottomRight(tagRECT* rect, tagPOINT* point)
		{
			<Module>.L_Rect_BottomRight(rect, point);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0001DCFC File Offset: 0x0001D0FC
		public unsafe static void L_Rect_BottomLeft(tagRECT* rect, tagPOINT* point)
		{
			<Module>.L_Rect_BottomLeft(rect, point);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0001DD10 File Offset: 0x0001D110
		public unsafe static void L_Rect_Location(tagRECT* rect, tagPOINT* point)
		{
			<Module>.L_Rect_Location(rect, point);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0001DD24 File Offset: 0x0001D124
		public unsafe static void L_Rect_Size(tagRECT* rect, tagSIZE* size)
		{
			<Module>.L_Rect_Size(rect, size);
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0001DD38 File Offset: 0x0001D138
		public unsafe static int L_Rect_ContainsPoint(tagRECT* rect, tagPOINT* testPoint)
		{
			return <Module>.L_Rect_ContainsPoint(rect, testPoint);
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0001DD4C File Offset: 0x0001D14C
		public unsafe static int L_Rect_ContainsRect(tagRECT* rect, tagRECT* testRect)
		{
			return <Module>.L_Rect_ContainsRect(rect, testRect);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0001DD60 File Offset: 0x0001D160
		public unsafe static void L_Rect_Inflate(tagRECT* rect, tagSIZE* size)
		{
			<Module>.L_Rect_Inflate(rect, size);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0001DD74 File Offset: 0x0001D174
		public unsafe static void L_Rect_Intersect(tagRECT* rect, tagRECT* rect1, tagRECT* rect2)
		{
			<Module>.L_Rect_Intersect(rect, rect1, rect2);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0001DD8C File Offset: 0x0001D18C
		public unsafe static int L_Rect_IntersectsWith(tagRECT* rect, tagRECT* testRect)
		{
			return <Module>.L_Rect_IntersectsWith(rect, testRect);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0001DDA0 File Offset: 0x0001D1A0
		public unsafe static void L_Rect_Union(tagRECT* rect, tagRECT* rect1, tagRECT* rect2)
		{
			<Module>.L_Rect_Union(rect, rect1, rect2);
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0001DDB8 File Offset: 0x0001D1B8
		public unsafe static void L_Rect_Offset(tagRECT* rect, tagSIZE* size)
		{
			<Module>.L_Rect_Offset(rect, size);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0001DDCC File Offset: 0x0001D1CC
		public unsafe static void L_Rect_ToRectD(tagRECT* rect, L_RECTD* result)
		{
			<Module>.L_Rect_ToRectD(rect, result);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0001DDE0 File Offset: 0x0001D1E0
		public unsafe static void L_PointD_Make(L_POINTD* point, double x, double y)
		{
			<Module>.L_PointD_Make(point, x, y);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0001DDF8 File Offset: 0x0001D1F8
		public unsafe static void L_PointD_Empty(L_POINTD* point)
		{
			<Module>.L_PointD_Empty(point);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0001DE0C File Offset: 0x0001D20C
		public unsafe static int L_PointD_IsEmpty(L_POINTD* point)
		{
			return <Module>.L_PointD_IsEmpty(point);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0001DE20 File Offset: 0x0001D220
		public unsafe static int L_PointD_IsEqual(L_POINTD* point1, L_POINTD* point2)
		{
			return <Module>.L_PointD_IsEqual(point1, point2);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0001DE34 File Offset: 0x0001D234
		public unsafe static void L_PointD_Multiply(L_POINTD* point, L_MATRIX* matrix)
		{
			<Module>.L_PointD_Multiply(point, matrix);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0001DE48 File Offset: 0x0001D248
		public unsafe static void L_PointD_ToPoint(L_POINTD* point, tagPOINT* result)
		{
			<Module>.L_PointD_ToPoint(point, result);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0001DE5C File Offset: 0x0001D25C
		public unsafe static void L_SizeD_Make(L_SIZED* size, double width, double height)
		{
			<Module>.L_SizeD_Make(size, width, height);
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0001DE74 File Offset: 0x0001D274
		public unsafe static void L_SizeD_Empty(L_SIZED* size)
		{
			<Module>.L_SizeD_Empty(size);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0001DE88 File Offset: 0x0001D288
		public unsafe static int L_SizeD_IsEmpty(L_SIZED* size)
		{
			return <Module>.L_SizeD_IsEmpty(size);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0001DE9C File Offset: 0x0001D29C
		public unsafe static int L_SizeD_IsEqual(L_SIZED* size1, L_SIZED* size2)
		{
			return <Module>.L_SizeD_IsEqual(size1, size2);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0001DEB0 File Offset: 0x0001D2B0
		public unsafe static void L_SizeD_ToSize(L_SIZED* size, tagSIZE* result)
		{
			<Module>.L_SizeD_ToSize(size, result);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0001DEC4 File Offset: 0x0001D2C4
		public unsafe static void L_RectD_Make(L_RECTD* rect, double x, double y, double width, double height)
		{
			<Module>.L_RectD_Make(rect, x, y, width, height);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0001DEDC File Offset: 0x0001D2DC
		public unsafe static void L_RectD_FromLTRB(L_RECTD* rect, double left, double top, double right, double bottom)
		{
			<Module>.L_RectD_FromLTRB(rect, left, top, right, bottom);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0001DEF4 File Offset: 0x0001D2F4
		public unsafe static void L_RectD_Empty(L_RECTD* rect)
		{
			<Module>.L_RectD_Empty(rect);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0001DF08 File Offset: 0x0001D308
		public unsafe static int L_RectD_IsEmpty(L_RECTD* rect)
		{
			return <Module>.L_RectD_IsEmpty(rect);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0001DF1C File Offset: 0x0001D31C
		public unsafe static int L_RectD_IsEqual(L_RECTD* rect1, L_RECTD* rect2)
		{
			return <Module>.L_RectD_IsEqual(rect1, rect2);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0001DF30 File Offset: 0x0001D330
		public unsafe static double L_RectD_Left(L_RECTD* rect)
		{
			return <Module>.L_RectD_Left(rect);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0001DF44 File Offset: 0x0001D344
		public unsafe static double L_RectD_Right(L_RECTD* rect)
		{
			return <Module>.L_RectD_Right(rect);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0001DF58 File Offset: 0x0001D358
		public unsafe static double L_RectD_Top(L_RECTD* rect)
		{
			return <Module>.L_RectD_Top(rect);
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0001DF6C File Offset: 0x0001D36C
		public unsafe static double L_RectD_Bottom(L_RECTD* rect)
		{
			return <Module>.L_RectD_Bottom(rect);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0001DF80 File Offset: 0x0001D380
		public unsafe static void L_RectD_TopLeft(L_RECTD* rect, L_POINTD* point)
		{
			<Module>.L_RectD_TopLeft(rect, point);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0001DF94 File Offset: 0x0001D394
		public unsafe static void L_RectD_TopRight(L_RECTD* rect, L_POINTD* point)
		{
			<Module>.L_RectD_TopRight(rect, point);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0001DFA8 File Offset: 0x0001D3A8
		public unsafe static void L_RectD_BottomRight(L_RECTD* rect, L_POINTD* point)
		{
			<Module>.L_RectD_BottomRight(rect, point);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0001DFBC File Offset: 0x0001D3BC
		public unsafe static void L_RectD_BottomLeft(L_RECTD* rect, L_POINTD* point)
		{
			<Module>.L_RectD_BottomLeft(rect, point);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0001DFD0 File Offset: 0x0001D3D0
		public unsafe static void L_RectD_Location(L_RECTD* rect, L_POINTD* point)
		{
			<Module>.L_RectD_Location(rect, point);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0001DFE4 File Offset: 0x0001D3E4
		public unsafe static void L_RectD_Size(L_RECTD* rect, L_SIZED* size)
		{
			<Module>.L_RectD_Size(rect, size);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0001DFF8 File Offset: 0x0001D3F8
		public unsafe static int L_RectD_ContainsPoint(L_RECTD* rect, L_POINTD* testPoint)
		{
			return <Module>.L_RectD_ContainsPoint(rect, testPoint);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0001E00C File Offset: 0x0001D40C
		public unsafe static int L_RectD_ContainsRect(L_RECTD* rect, L_RECTD* testRect)
		{
			return <Module>.L_RectD_ContainsRect(rect, testRect);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0001E020 File Offset: 0x0001D420
		public unsafe static int L_RectD_IntersectsWith(L_RECTD* rect, L_RECTD* testRect)
		{
			return <Module>.L_RectD_IntersectsWith(rect, testRect);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0001E034 File Offset: 0x0001D434
		public unsafe static void L_RectD_Intersect(L_RECTD* rect, L_RECTD* rect1, L_RECTD* rect2)
		{
			<Module>.L_RectD_Intersect(rect, rect1, rect2);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0001E04C File Offset: 0x0001D44C
		public unsafe static void L_RectD_Union(L_RECTD* rect, L_RECTD* rect1, L_RECTD* rect2)
		{
			<Module>.L_RectD_Union(rect, rect1, rect2);
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0001E064 File Offset: 0x0001D464
		public unsafe static void L_RectD_Offset(L_RECTD* rect, L_SIZED* size)
		{
			<Module>.L_RectD_Offset(rect, size);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0001E078 File Offset: 0x0001D478
		public unsafe static void L_RectD_Inflate(L_RECTD* rect, L_SIZED* size)
		{
			<Module>.L_RectD_Inflate(rect, size);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0001E08C File Offset: 0x0001D48C
		public unsafe static void L_RectD_Scale(L_RECTD* rect, double scaleX, double scaleY)
		{
			<Module>.L_RectD_Scale(rect, scaleX, scaleY);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0001E0A4 File Offset: 0x0001D4A4
		public unsafe static void L_RectD_Transform(L_RECTD* rect, L_MATRIX* matrix)
		{
			<Module>.L_RectD_Transform(rect, matrix);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0001E0B8 File Offset: 0x0001D4B8
		public unsafe static void L_RectD_ToRect(L_RECTD* rect, tagRECT* result)
		{
			<Module>.L_RectD_ToRect(rect, result);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0001E0CC File Offset: 0x0001D4CC
		public unsafe static void L_LengthD_Make(L_LENGTHD* length, double value)
		{
			<Module>.L_LengthD_Make(length, value);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0001E0E0 File Offset: 0x0001D4E0
		public unsafe static int L_LengthD_IsEqual(L_LENGTHD* length1, L_LENGTHD* length2)
		{
			return <Module>.L_LengthD_IsEqual(length1, length2);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0001E0F4 File Offset: 0x0001D4F4
		public unsafe static void L_Matrix_Set(L_MATRIX* matrix, double m11, double m12, double m21, double m22, double offsetX, double offsetY)
		{
			<Module>.L_Matrix_Set(matrix, m11, m12, m21, m22, offsetX, offsetY);
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0001E110 File Offset: 0x0001D510
		public unsafe static void L_Matrix_Identity(L_MATRIX* matrix)
		{
			<Module>.L_Matrix_Identity(matrix);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0001E124 File Offset: 0x0001D524
		public unsafe static int L_Matrix_IsIdentity(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_IsIdentity(matrix);
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0001E138 File Offset: 0x0001D538
		public unsafe static double L_Matrix_Determinant(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_Determinant(matrix);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0001E14C File Offset: 0x0001D54C
		public unsafe static int L_Matrix_HasInverse(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_HasInverse(matrix);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0001E160 File Offset: 0x0001D560
		public unsafe static double L_Matrix_GetM11(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetM11(matrix);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0001E174 File Offset: 0x0001D574
		public unsafe static void L_Matrix_SetM11(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetM11(matrix, value);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0001E188 File Offset: 0x0001D588
		public unsafe static double L_Matrix_GetM12(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetM12(matrix);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0001E19C File Offset: 0x0001D59C
		public unsafe static void L_Matrix_SetM12(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetM12(matrix, value);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0001E1B0 File Offset: 0x0001D5B0
		public unsafe static double L_Matrix_GetM21(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetM21(matrix);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0001E1C4 File Offset: 0x0001D5C4
		public unsafe static void L_Matrix_SetM21(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetM21(matrix, value);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0001E1D8 File Offset: 0x0001D5D8
		public unsafe static double L_Matrix_GetM22(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetM22(matrix);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0001E1EC File Offset: 0x0001D5EC
		public unsafe static void L_Matrix_SetM22(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetM22(matrix, value);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0001E200 File Offset: 0x0001D600
		public unsafe static double L_Matrix_GetOffsetX(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetOffsetX(matrix);
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0001E214 File Offset: 0x0001D614
		public unsafe static void L_Matrix_SetOffsetX(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetOffsetX(matrix, value);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0001E228 File Offset: 0x0001D628
		public unsafe static double L_Matrix_GetOffsetY(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_GetOffsetY(matrix);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0001E23C File Offset: 0x0001D63C
		public unsafe static void L_Matrix_SetOffsetY(L_MATRIX* matrix, double value)
		{
			<Module>.L_Matrix_SetOffsetY(matrix, value);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0001E250 File Offset: 0x0001D650
		public unsafe static void L_Matrix_Multiply(L_MATRIX* result, L_MATRIX* matrix1, L_MATRIX* matrix2)
		{
			<Module>.L_Matrix_Multiply(result, matrix1, matrix2);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0001E268 File Offset: 0x0001D668
		public unsafe static void L_Matrix_Append(L_MATRIX* result, L_MATRIX* matrix)
		{
			<Module>.L_Matrix_Append(result, matrix);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0001E27C File Offset: 0x0001D67C
		public unsafe static void L_Matrix_Prepend(L_MATRIX* result, L_MATRIX* matrix)
		{
			<Module>.L_Matrix_Prepend(result, matrix);
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0001E290 File Offset: 0x0001D690
		public unsafe static void L_Matrix_Rotate(L_MATRIX* matrix, double degrees)
		{
			<Module>.L_Matrix_Rotate(matrix, degrees);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0001E2A4 File Offset: 0x0001D6A4
		public unsafe static void L_Matrix_RotatePrepend(L_MATRIX* matrix, double degrees)
		{
			<Module>.L_Matrix_RotatePrepend(matrix, degrees);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0001E2B8 File Offset: 0x0001D6B8
		public unsafe static void L_Matrix_RotateAt(L_MATRIX* matrix, double degrees, double centerX, double centerY)
		{
			<Module>.L_Matrix_RotateAt(matrix, degrees, centerX, centerY);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0001E2D0 File Offset: 0x0001D6D0
		public unsafe static void L_Matrix_RotateAtPrepend(L_MATRIX* matrix, double degrees, double centerX, double centerY)
		{
			<Module>.L_Matrix_RotateAtPrepend(matrix, degrees, centerX, centerY);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0001E2E8 File Offset: 0x0001D6E8
		public unsafe static void L_Matrix_Scale(L_MATRIX* matrix, double scaleX, double scaleY)
		{
			<Module>.L_Matrix_Scale(matrix, scaleX, scaleY);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0001E300 File Offset: 0x0001D700
		public unsafe static void L_Matrix_ScalePrepend(L_MATRIX* matrix, double scaleX, double scaleY)
		{
			<Module>.L_Matrix_ScalePrepend(matrix, scaleX, scaleY);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0001E318 File Offset: 0x0001D718
		public unsafe static void L_Matrix_ScaleAt(L_MATRIX* matrix, double scaleX, double scaleY, double centerX, double centerY)
		{
			<Module>.L_Matrix_ScaleAt(matrix, scaleX, scaleY, centerX, centerY);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0001E330 File Offset: 0x0001D730
		public unsafe static void L_Matrix_ScaleAtPrepend(L_MATRIX* matrix, double scaleX, double scaleY, double centerX, double centerY)
		{
			<Module>.L_Matrix_ScaleAtPrepend(matrix, scaleX, scaleY, centerX, centerY);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0001E348 File Offset: 0x0001D748
		public unsafe static void L_Matrix_Skew(L_MATRIX* matrix, double degreesX, double degreesY)
		{
			<Module>.L_Matrix_Skew(matrix, degreesX, degreesY);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0001E360 File Offset: 0x0001D760
		public unsafe static void L_Matrix_SkewPrepend(L_MATRIX* matrix, double degreesX, double degreesY)
		{
			<Module>.L_Matrix_SkewPrepend(matrix, degreesX, degreesY);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0001E378 File Offset: 0x0001D778
		public unsafe static void L_Matrix_Translate(L_MATRIX* matrix, double offsetX, double offsetY)
		{
			<Module>.L_Matrix_Translate(matrix, offsetX, offsetY);
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0001E390 File Offset: 0x0001D790
		public unsafe static void L_Matrix_TranslatePrepend(L_MATRIX* matrix, double offsetX, double offsetY)
		{
			<Module>.L_Matrix_TranslatePrepend(matrix, offsetX, offsetY);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0001E3A8 File Offset: 0x0001D7A8
		public unsafe static void L_Matrix_TransformPoint(L_MATRIX* matrix, L_POINTD* point)
		{
			<Module>.L_Matrix_TransformPoint(matrix, point);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0001E3BC File Offset: 0x0001D7BC
		public unsafe static void L_Matrix_TransformVector(L_MATRIX* matrix, L_POINTD* point)
		{
			<Module>.L_Matrix_TransformVector(matrix, point);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0001E3D0 File Offset: 0x0001D7D0
		public unsafe static void L_Matrix_TransformPoints(L_MATRIX* matrix, L_POINTD* points, uint count)
		{
			<Module>.L_Matrix_TransformPoints(matrix, points, count);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0001E3E8 File Offset: 0x0001D7E8
		public unsafe static void L_Matrix_TransformRect(L_MATRIX* matrix, L_RECTD* rect)
		{
			<Module>.L_Matrix_TransformRect(matrix, rect);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0001E3FC File Offset: 0x0001D7FC
		public unsafe static int L_Matrix_Invert(L_MATRIX* matrix)
		{
			return <Module>.L_Matrix_Invert(matrix);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0001E410 File Offset: 0x0001D810
		public unsafe static int L_Matrix_IsEqual(L_MATRIX* matrix1, L_MATRIX* matrix2)
		{
			return <Module>.L_Matrix_IsEqual(matrix1, matrix2);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0001E424 File Offset: 0x0001D824
		public static int L_Double_AreClose(double value1, double value2)
		{
			return <Module>.L_Double_AreClose(value1, value2);
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0001E438 File Offset: 0x0001D838
		public static int L_Double_LessThan(double value1, double value2)
		{
			return <Module>.L_Double_LessThan(value1, value2);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0001E44C File Offset: 0x0001D84C
		public static int L_Double_GreaterThan(double value1, double value2)
		{
			return <Module>.L_Double_GreaterThan(value1, value2);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0001E460 File Offset: 0x0001D860
		public static int L_Double_LessThanOrClose(double value1, double value2)
		{
			return <Module>.L_Double_LessThanOrClose(value1, value2);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0001E474 File Offset: 0x0001D874
		public static int L_Double_GreaterThanOrClose(double value1, double value2)
		{
			return <Module>.L_Double_GreaterThanOrClose(value1, value2);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0001E488 File Offset: 0x0001D888
		public static int L_Double_IsOne(double value)
		{
			return <Module>.L_Double_IsOne(value);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0001E49C File Offset: 0x0001D89C
		public static int L_Double_IsZero(double value)
		{
			return <Module>.L_Double_IsZero(value);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0001E4B0 File Offset: 0x0001D8B0
		public unsafe static int L_Double_AreClosePoints(L_POINTD* point1, L_POINTD* point2)
		{
			return <Module>.L_Double_AreClosePoints(point1, point2);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0001E4C4 File Offset: 0x0001D8C4
		public unsafe static int L_Double_AreCloseSizes(L_SIZED* size1, L_SIZED* size2)
		{
			return <Module>.L_Double_AreCloseSizes(size1, size2);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0001E4D8 File Offset: 0x0001D8D8
		public unsafe static int L_Double_AreCloseRects(L_RECTD* rect1, L_RECTD* rect2)
		{
			return <Module>.L_Double_AreCloseRects(rect1, rect2);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0001E4EC File Offset: 0x0001D8EC
		public static int L_Double_IsBetweenZeroAndOne(double val)
		{
			return <Module>.L_Double_IsBetweenZeroAndOne(val);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0001E500 File Offset: 0x0001D900
		public static int L_Double_DoubleToInt(double val)
		{
			return <Module>.L_Double_DoubleToInt(val);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0001E514 File Offset: 0x0001D914
		public unsafe static int L_Double_RectHasNaN(L_RECTD* rect)
		{
			return <Module>.L_Double_RectHasNaN(rect);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0001E528 File Offset: 0x0001D928
		public static int L_Double_IsNaN(double value)
		{
			return <Module>.L_Double_IsNaN(value);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0001E53C File Offset: 0x0001D93C
		public static int L_Double_IsInfinity(double value)
		{
			return <Module>.L_Double_IsInfinity(value);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0001E550 File Offset: 0x0001D950
		public static double L_Double_NormalizeAngle(double angle)
		{
			return <Module>.L_Double_NormalizeAngle(angle);
		}
	}
}
