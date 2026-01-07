using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019F RID: 415
	[Serializable]
	public class SysUserPrinterCollection : ActiveList<SysUserPrinter, SysUserPrinterCollection>
	{
		// Token: 0x0600314B RID: 12619 RVA: 0x000C29B8 File Offset: 0x000C0BB8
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
