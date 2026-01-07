using System;
using System.Runtime.Serialization;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E5 RID: 229
	[Serializable]
	public class ConversionNotSupportedException : ApplicationException
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x000143B2 File Offset: 0x000133B2
		public ConversionNotSupportedException()
		{
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000143BA File Offset: 0x000133BA
		public ConversionNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000143C3 File Offset: 0x000133C3
		public ConversionNotSupportedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000143CD File Offset: 0x000133CD
		protected ConversionNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x000143D7 File Offset: 0x000133D7
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue)
		{
			return ConversionNotSupportedException.Create(destinationType, sourceValue, null);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000143E4 File Offset: 0x000133E4
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue, Exception innerException)
		{
			if (sourceValue == null)
			{
				return new ConversionNotSupportedException("Cannot convert value [null] to type [" + destinationType + "]", innerException);
			}
			return new ConversionNotSupportedException(string.Concat(new object[]
			{
				"Cannot convert from type [",
				sourceValue.GetType(),
				"] value [",
				sourceValue,
				"] to type [",
				destinationType,
				"]"
			}), innerException);
		}
	}
}
