using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F7 RID: 503
	[Serializable]
	public class SysLockObjectCollection : ActiveList<SysLockObject, SysLockObjectCollection>
	{
		// Token: 0x06004118 RID: 16664 RVA: 0x0010DA00 File Offset: 0x0010BC00
		public SysLockObjectCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysLockObject sysLockObject = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysLockObject.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysLockObject, null);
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
						base.Remove(sysLockObject);
						break;
					}
				}
			}
			return this;
		}
	}
}
