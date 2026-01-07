using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022F RID: 559
	[Serializable]
	public class SysUserPrinterCollection : ActiveList<SysUserPrinter, SysUserPrinterCollection>
	{
		// Token: 0x06004611 RID: 17937 RVA: 0x0011C420 File Offset: 0x0011A620
		public SysUserPrinterCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysUserPrinter sysUserPrinter = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysUserPrinter.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysUserPrinter, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(sysUserPrinter);
						break;
					}
				}
			}
			return this;
		}
	}
}
