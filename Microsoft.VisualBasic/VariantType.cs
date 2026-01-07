using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates the type of a variant object, returned by the VarType function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000045 RID: 69
	public enum VariantType
	{
		/// <summary>
		///               Null reference. This member is equivalent to the Visual Basic constant vbEmpty.
		///           </summary>
		// Token: 0x04000193 RID: 403
		Empty,
		/// <summary>
		///               Null object. This member is equivalent to the Visual Basic constant vbNull.
		///           </summary>
		// Token: 0x04000194 RID: 404
		Null,
		/// <summary>Short. (-32,768 through 32,767.)
		///           </summary>
		// Token: 0x04000195 RID: 405
		Short,
		/// <summary>Integer. (-2,147,483,648 through 2,147,483,647.) This member is equivalent to the Visual Basic constant vbInteger.
		///           </summary>
		// Token: 0x04000196 RID: 406
		Integer,
		/// <summary>Single. (-3.402823E+38 through -1.401298E-45 for negative values; 1.401298E-45 through 3.402823E+38 for positive values.) This member is equivalent to the Visual Basic constant vbSingle.
		///           </summary>
		// Token: 0x04000197 RID: 407
		Single,
		/// <summary>Double. (-1.79769313486231E+308 through -4.94065645841247E-324 for negative values; 4.94065645841247E-324 through 1.79769313486231E+308 for positive values.) This member is equivalent to the Visual Basic constant vbDouble.
		///           </summary>
		// Token: 0x04000198 RID: 408
		Double,
		/// <summary>
		///               Currency. This member is equivalent to the Visual Basic constant vbCurrency.
		///           </summary>
		// Token: 0x04000199 RID: 409
		Currency,
		/// <summary>Date. (0:00:00 on January 1, 0001 through 11:59:59 PM on December 31, 9999.) This member is equivalent to the Visual Basic constant vbDate.
		///           </summary>
		// Token: 0x0400019A RID: 410
		Date,
		/// <summary>String. (0 to approximately 2 billion Unicode characters.) This member is equivalent to the Visual Basic constant vbString.
		///           </summary>
		// Token: 0x0400019B RID: 411
		String,
		/// <summary>
		///               Any type can be stored in a variable of type Object. This member is equivalent to the Visual Basic constant vbObject.
		///           </summary>
		// Token: 0x0400019C RID: 412
		Object,
		/// <summary>
		///   <see cref="T:System.Exception" />
		/// </summary>
		// Token: 0x0400019D RID: 413
		Error,
		/// <summary>Boolean. (True or False.) This member is equivalent to the Visual Basic constant vbBoolean.
		///           </summary>
		// Token: 0x0400019E RID: 414
		Boolean,
		/// <summary>Variant. This member is equivalent to the Visual Basic constant vbVariant.
		///           </summary>
		// Token: 0x0400019F RID: 415
		Variant,
		/// <summary>
		///               DataObject.
		///           </summary>
		// Token: 0x040001A0 RID: 416
		DataObject,
		/// <summary>Decimal. (0 through +/-79,228,162,514,264,337,593,543,950,335 with no decimal point; 0 through +/-7.9228162514264337593543950335 with 28 places to the right of the decimal; smallest non-zero number is +/-0.0000000000000000000000000001.) This member is equivalent to the Visual Basic constant vbDecimal.
		///           </summary>
		// Token: 0x040001A1 RID: 417
		Decimal,
		/// <summary>Byte. (0 through 255.) This member is equivalent to the Visual Basic constant vbByte.
		///           </summary>
		// Token: 0x040001A2 RID: 418
		Byte = 17,
		/// <summary>Char. (0 through 65535.) This member is equivalent to the Visual Basic constant vbChar.
		///           </summary>
		// Token: 0x040001A3 RID: 419
		Char,
		/// <summary>Long. (-9,223,372,036,854,775,808 through 9,223,372,036,854,775,807.) This member is equivalent to the Visual Basic constant vbLong.
		///           </summary>
		// Token: 0x040001A4 RID: 420
		Long = 20,
		/// <summary>
		///               User-defined type. Each member of the structure has a range determined by its data type and independent of the ranges of the other members. This member is equivalent to the Visual Basic constant vbUserDefinedType.
		///           </summary>
		// Token: 0x040001A5 RID: 421
		UserDefinedType = 36,
		/// <summary>
		///               Array. This member is equivalent to the Visual Basic constant vbArray.
		///           </summary>
		// Token: 0x040001A6 RID: 422
		Array = 8192
	}
}
