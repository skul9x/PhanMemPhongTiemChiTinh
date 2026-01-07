using System;
using System.Drawing;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x02000491 RID: 1169
	internal class Com2ColorConverter : Com2DataTypeToManagedDataTypeConverter
	{
		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06004E58 RID: 20056 RVA: 0x0014297F File Offset: 0x00140B7F
		public override Type ManagedType
		{
			get
			{
				return typeof(Color);
			}
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x0014298C File Offset: 0x00140B8C
		public override object ConvertNativeToManaged(object nativeValue, Com2PropertyDescriptor pd)
		{
			int oleColor = 0;
			if (nativeValue is uint)
			{
				oleColor = (int)((uint)nativeValue);
			}
			else if (nativeValue is int)
			{
				oleColor = (int)nativeValue;
			}
			return ColorTranslator.FromOle(oleColor);
		}

		// Token: 0x06004E5A RID: 20058 RVA: 0x001429C8 File Offset: 0x00140BC8
		public override object ConvertManagedToNative(object managedValue, Com2PropertyDescriptor pd, ref bool cancelSet)
		{
			cancelSet = false;
			if (managedValue == null)
			{
				managedValue = Color.Black;
			}
			if (managedValue is Color)
			{
				return ColorTranslator.ToOle((Color)managedValue);
			}
			return 0;
		}
	}
}
